using Asemukele_Management_and_Scheduling_System.DataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Transactions;
using System.Data.SqlClient;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class AddSchedule : UserControl
    {
        public event EventHandler ScheduleSaved;
        Form5 form5 = new Form5();
        public AddSchedule()
        {
            try
            {
                InitializeComponent();
                this.scheduleTableAdapter = new Asemukele_Management_and_Scheduling_System.DataSet1TableAdapters.ScheduleTableAdapter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private int? _claimId;
        private bool _isLoadingSchedule = false;

        public AddSchedule(int? claimId) : this()
        {
            _claimId = claimId;
        }
        private void UseTransaction(SqlConnection conn, SqlTransaction tx)
        {
            scheduleTableAdapter.Connection = conn; scheduleTableAdapter.Transaction = tx;
            employee_ScheduleTableAdapter.Connection = conn; employee_ScheduleTableAdapter.Transaction = tx;
            clientTableAdapter1.Connection = conn; clientTableAdapter1.Transaction = tx;
            beneficiaryTableAdapter1.Connection = conn; beneficiaryTableAdapter1.Transaction = tx;
            policyTableAdapter.Connection = conn; policyTableAdapter.Transaction = tx;
            transportTableAdapter.Connection = conn; transportTableAdapter.Transaction = tx;
            employeeTableAdapter.Connection = conn; employeeTableAdapter.Transaction = tx;
            claimTableAdapter.Connection = conn; claimTableAdapter.Transaction = tx;
        }
        public void RefreshData()
        {
            try
            {
                scheduleTableAdapter.Fill(dataSet1.Schedule);
                changeStatus();

                clientTableAdapter1.FillBy(dataSet1.Client);
                comboClientID.DataSource = dataSet1.Client;
                comboClientID.DisplayMember = "Client_ID";
                comboClientID.ValueMember = "Client_ID";

                comboClientID.SelectedIndex = -1;
                idNumberComboBox.SelectedIndex = -1;
                firstNameComboBox.SelectedIndex = -1;
                surnameComboBox.SelectedIndex = -1;
                numberComboBox.SelectedIndex = -1;
                benefComboBox.SelectedIndex = -1;
                casketComboBox.SelectedIndex = -1;
                policyNameTxt.Text = string.Empty;

                employeeTableAdapter.FillByEmployeeStatus(dataSet1.Employee, "Active");
                employeeComboBox.DataSource = dataSet1.Employee;
                employeeComboBox.DisplayMember = "firstName";
                employeeComboBox.SelectedIndex = -1;

                transportTableAdapter.FillByTransportStatus(dataSet1.Transport, "Available", "Active");
                cmbTransport.DataSource = dataSet1.Transport;
                cmbTransport.DisplayMember = "vehicleType";
                cmbTransport.SelectedIndex = -1;

                provinceComboBox.SelectedIndex = -1;
                cityTextBox.Clear();
                postalCodeTextBox.Clear();
                streetTextBox.Clear();
                radioButton1.Checked = true;
                radioButton2.Checked = false;

                //int employeeID = Convert.ToInt32(employee_ScheduleTableAdapter.GetEmployeeIDByAvailableTime(DateTime.Now));
                //if (employeeID != 0)
                //{
                //    employeeTableAdapter.UpdateEmployeeStatus(employeeID);
                //    scheduleTableAdapter.UpdateScheduleStatusByCurrentDate(DateTime.Now);
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private bool IsCompletingClaim()
        {
            return _claimId.HasValue;
        }

        private void SetClientInformationReadOnly(bool readOnly)
        {
            // Schedule information
            scheduleTimePicker.Enabled = !readOnly;
            startTimePicker.Enabled = !readOnly;
            endTimePicker.Enabled = !readOnly;

            // Client information
            comboClientID.Enabled = !readOnly;
            idNumberComboBox.Enabled = !readOnly;
            firstNameComboBox.Enabled = !readOnly;
            surnameComboBox.Enabled = !readOnly;
            numberComboBox.Enabled = !readOnly;

            // Address information
            provinceComboBox.Enabled = !readOnly;
            cityTextBox.ReadOnly = readOnly;
            streetTextBox.ReadOnly = readOnly;
            postalCodeTextBox.ReadOnly = readOnly;

            // Policy information
            policyNameTxt.ReadOnly = readOnly;

            // Beneficiary radio buttons
            radioButton1.Enabled = !readOnly;
            radioButton2.Enabled = !readOnly;
        }

        private void UpdateBeneficiaryControl()
        {
            benefComboBox.Enabled =
                !IsCompletingClaim() && radioButton2.Checked;
        }

        private void ApplyScheduleMode()
        {
            bool completingClaim = IsCompletingClaim();

            SetClientInformationReadOnly(completingClaim);

            UpdateBeneficiaryControl();

            // These must always be editable
            employeeComboBox.Enabled = true;
            cmbTransport.Enabled = true;
            casketComboBox.Enabled = true;
        }

        private void AddSchedule_Load(object sender, EventArgs e)
        {
            _isLoadingSchedule = true;

            try
            {
                RefreshData();

                // Fresh schedule: no claim information to load.
                if (!IsCompletingClaim())
                    return;

                // Load claim information.
                claimTableAdapter.FillByClaimID(dataSet1.Claim, _claimId.Value);

                var claim = dataSet1.Claim.FindByClaimID(_claimId.Value);

                if (claim == null)
                    throw new InvalidOperationException("Claim not found.");

                // Schedule information
                scheduleTimePicker.Value = claim.FuneralDate;
                startTimePicker.Value = DateTime.Today + claim.StartTime;
                endTimePicker.Value = DateTime.Today + claim.EndTime;

                // Address information
                provinceComboBox.SelectedIndex =
                    provinceComboBox.FindStringExact(claim.Province);

                cityTextBox.Text = claim.City;
                streetTextBox.Text = claim.StreetName;
                postalCodeTextBox.Text = claim.Postal_Code;

                // Client information
                // Client information
                comboClientID.SelectedValue = claim.ClientID;

                // Use SelectedIndex for the other client ComboBoxes.
                // They do not have ValueMember configured.
                int clientIndex = comboClientID.SelectedIndex;

                if (clientIndex != -1)
                {
                    idNumberComboBox.SelectedIndex = clientIndex;
                    firstNameComboBox.SelectedIndex = clientIndex;
                    surnameComboBox.SelectedIndex = clientIndex;
                    numberComboBox.SelectedIndex = clientIndex;
                }

                // Determine whether the claim is for the client
                // or for one of the client's beneficiaries.
                bool hasBeneficiary = !claim.IsBeneficiaryIDNull();

                if (hasBeneficiary)
                {
                    radioButton1.Checked = false;
                    radioButton2.Checked = true;

                    // Select the beneficiary recorded in the claim.
                    benefComboBox.SelectedValue = claim.BeneficiaryID;
                }
                else
                {
                    radioButton1.Checked = true;
                    radioButton2.Checked = false;

                    // No beneficiary exists for this claim.
                    benefComboBox.SelectedIndex = -1;
                }

                // Policy information
                if (!claim.IsPolicyIDNull())
                {
                    int policyTypeId = Convert.ToInt32(policyTableAdapter.GetPolicyTypeIDByClientID(claim.ClientID));
                    policyNameTxt.Text = Convert.ToString(policyTypeTableAdapter.GetPolicyNameByPolicyID(policyTypeId));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                _isLoadingSchedule = false;

                // Apply the correct permissions after loading.
                ApplyScheduleMode();
            }
        }

        bool OnlyLetters(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                    return false;
            }
            return true;
        }

        public void displaySchedule()
        {
            try
            {
                string scheduleInfo = $"ASEMUKELE FUNERAL SERVICE\n" +
                                  $"Schedule Date: {scheduleTimePicker.Value.ToShortDateString()}\n" +
                                  $"Start Time: {startTimePicker.Value.ToShortTimeString()}\n" +
                                  $"End Time: {endTimePicker.Value.ToShortTimeString()}\n" +
                                  $"Client: {comboClientID.Text} - {firstNameComboBox.Text} {surnameComboBox.Text}\n" +
                                  $"Employee: {employeeComboBox.Text}\n" +
                                  $"Casket: {casketComboBox.Text}\n" +
                                  $"Transport: {cmbTransport.Text}\n" +
                                  $"Policy Name: {policyNameTxt.Text}\n" +
                                  $"Beneficiary: {benefComboBox.Text}\n" +
                                  $"Province: {provinceComboBox.Text}\n" +
                                  $"City: {cityTextBox.Text}\n" +
                                  $"Street: {streetTextBox.Text}\n" +
                                  $"Postal Code: {postalCodeTextBox.Text}";
                MessageBox.Show(scheduleInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (employeeComboBox.SelectedValue == null || cmbTransport.SelectedValue == null || casketComboBox.SelectedValue == null)
            {
                MessageBox.Show("Select a driver, transport and casket.");
                return;
            }
            try
            {
                bool validRadioSelection = radioButton1.Checked || radioButton2.Checked;

                bool validBeneficiarySelection =
                    radioButton1.Checked ||
                    (radioButton2.Checked && benefComboBox.SelectedIndex != -1);

                if (comboClientID.SelectedIndex != -1 &&
                    idNumberComboBox.SelectedIndex != -1 &&
                    firstNameComboBox.SelectedIndex != -1 &&
                    surnameComboBox.SelectedIndex != -1 &&
                    numberComboBox.SelectedIndex != -1 &&
                    casketComboBox.SelectedIndex != -1 &&
                    cmbTransport.SelectedIndex != -1 &&
                    provinceComboBox.SelectedIndex != -1 &&
                    validRadioSelection &&
                    validBeneficiarySelection &&
                    !string.IsNullOrWhiteSpace(streetTextBox.Text) &&
                    OnlyLetters(cityTextBox.Text) &&
                    streetTextBox.Text.Any(char.IsLetter) &&
                    postalCodeTextBox.Text.All(char.IsDigit) &&
                    postalCodeTextBox.Text.Length == 4)
                {
                    int policyId = Convert.ToInt32(policyTableAdapter.GetPolicyTypeIDByClientID(Convert.ToInt32(comboClientID.SelectedValue.ToString())));
                    string selectedClientFirstName = Convert.ToString(((DataRowView)comboClientID.SelectedItem)["Client_Name"]);
                    string selectedClientSurname = Convert.ToString(((DataRowView)comboClientID.SelectedItem)["Client_Surname"]);
                    string ClientFullName = selectedClientFirstName + " " + selectedClientSurname;
                    int selectedClientID = Convert.ToInt32(((DataRowView)comboClientID.SelectedItem)["Client_ID"]);
                    string policyStatus = Convert.ToString(policyTableAdapter.GetPolicyStatusByClientID(selectedClientID));
                    if (string.Equals(policyStatus, "Active", StringComparison.OrdinalIgnoreCase))
                    {
                        DateTime newDate = scheduleTimePicker.Value.Date;
                        TimeSpan newStart = startTimePicker.Value.TimeOfDay;
                        TimeSpan newEnd = endTimePicker.Value.TimeOfDay;

                        bool overlap = dataSet1.Schedule.Rows
                            .Cast<DataSet1.ScheduleRow>()
                            .Any(r => r.ClientName == ClientFullName
                                   && r.scheduleDate.Date == newDate
                                   && newStart < r.endTime
                                   && newEnd > r.startTime);
                        if (newEnd <= newStart)
                        {
                            MessageBox.Show("The end time must be after the start time.");
                            return;
                        }

                        if (overlap)
                        {
                            MessageBox.Show("YOU ALREADY HAVE A SCHEDULE ON THIS DATE. Please choose another date or time.");
                        }
                        else if (scheduleTimePicker.Value.Date == DateTime.Today)
                        {
                            MessageBox.Show("YOU CANNOT SCHEDULE A FUNERAL FOR TODAY. Please choose another date.");
                        }
                        else
                        {
                            string policyName = Convert.ToString(((DataRowView)casketComboBox.SelectedItem)["PolicyType"]);
                            int casketID = Convert.ToInt32(casketTableAdapter.GetIDByName(policyName));
                            int transportID = Convert.ToInt32(((DataRowView)cmbTransport.SelectedItem)["transportID"]);
                            int policyID = Convert.ToInt32(policyTypeTableAdapter.GetIDByName(policyNameTxt.Text));
                            int clientID = Convert.ToInt32(((DataRowView)comboClientID.SelectedItem)["Client_ID"]);
                            int? beneficiaryID = null;

                            if (radioButton2.Checked)
                            {
                                if (benefComboBox.SelectedValue == null ||
                                    benefComboBox.SelectedValue == DBNull.Value)
                                {
                                    MessageBox.Show("Please select a beneficiary.");
                                    return;
                                }

                                beneficiaryID = Convert.ToInt32(benefComboBox.SelectedValue);
                            }
                            TimeSpan start = startTimePicker.Value.TimeOfDay;
                            TimeSpan end = endTimePicker.Value.TimeOfDay;
                            int employeeID = Convert.ToInt32(((DataRowView)employeeComboBox.SelectedItem)["EmployeeID"]);
                            string driverName = Convert.ToString(((DataRowView)employeeComboBox.SelectedItem)["firstName"]) + " " +
                                                Convert.ToString(((DataRowView)employeeComboBox.SelectedItem)["lastName"]);

                            string connString = scheduleTableAdapter.Connection.ConnectionString;
                            SqlConnection txConn = new SqlConnection(connString);
                            txConn.Open();
                            SqlTransaction tx = txConn.BeginTransaction();

                            try
                            {
                                UseTransaction(txConn, tx);

                                int scheduleID = 0;

                                if (radioButton1.Checked)
                                {
                                    scheduleID = InsertScheduleAndShift(txConn, tx, null, start, end, employeeID, driverName);
                                    clientTableAdapter1.UpdateStatus("Inactive", clientID);
                                    beneficiaryTableAdapter1.UpdateStatusByClientID(clientID);
                                    policyTableAdapter.UpdateStatusByClientID(clientID);
                                }
                                else if (radioButton2.Checked)
                                {
                                    scheduleID = InsertScheduleAndShift(txConn, tx, benefComboBox.Text, start, end, employeeID, driverName);
                                    beneficiaryTableAdapter1.UpdateStatus("Inactive", beneficiaryID.Value);
                                }

                                if (scheduleID == 0)
                                    throw new InvalidOperationException("Select whether the schedule is for the client or the beneficiary.");

                                transportTableAdapter.UpdateStatusToUnavailable(transportID);
                                employeeTableAdapter.UpdateStatus(employeeID);

                                if (_claimId.HasValue)
                                {
                                    int rows = claimTableAdapter.ApproveClaim(scheduleID, _claimId.Value);
                                    if (rows == 0)
                                        throw new InvalidOperationException("This claim has already been responded to.");
                                }

                                tx.Commit();
                            }
                            catch
                            {
                                tx.Rollback();
                                throw;
                            }
                            finally
                            {
                                UseTransaction(new SqlConnection(connString), null);
                                tx.Dispose();
                                txConn.Dispose();
                            }

                            displaySchedule();
                            RefreshData();
                            form5?.refreshGrid();

                            ScheduleSaved?.Invoke(this, EventArgs.Empty);   // tells Claims to close the popup and refresh
                        }
                    }
                    else if (string.Equals(policyStatus, "Waiting Period", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("YOU ARE IN A WAITING PERIOD. You do not qualify to book funeral.");
                    }
                    else if (string.Equals(policyStatus, "Lapsed", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("YOUR POLICY ELAPSED. You do not qualify to book funeral.");
                    }
                }
                else
                {
                    MessageBox.Show("Select or Enter all and valid informations");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboClientID.SelectedIndex != -1)
                {
                    int selectedClientID = Convert.ToInt32(((DataRowView)comboClientID.SelectedItem)["Client_ID"]);
                    beneficiaryTableAdapter1.FillByClientID(
                        dataSet1.Beneficiary,
                        Convert.ToInt16(selectedClientID)
                    );

                    int policyId = Convert.ToInt32(
                        policyTableAdapter.GetPolicyTypeIDByClientID(selectedClientID)
                    );

                    benefComboBox.DataSource = dataSet1.Beneficiary;
                    benefComboBox.DisplayMember = "FirstName";
                    benefComboBox.ValueMember = "BeneficiaryID";

                    // Prevent automatic selection of the first beneficiary.
                    benefComboBox.SelectedIndex = -1;

                    UpdateBeneficiaryControl();
                    string policyname = Convert.ToString(policyTypeTableAdapter.GetPolicyNameByPolicyID(policyId));
                    policyNameTxt.Text = policyname;

                    casketTableAdapter.FillByPolicyName(dataSet1.Casket, policyname);
                    casketComboBox.DataSource = dataSet1.Casket;
                    casketComboBox.DisplayMember = "Material";

                    idNumberComboBox.SelectedIndex = comboClientID.SelectedIndex;
                    firstNameComboBox.SelectedIndex = comboClientID.SelectedIndex;
                    surnameComboBox.SelectedIndex = comboClientID.SelectedIndex;
                    numberComboBox.SelectedIndex = comboClientID.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void idNumberComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if(idNumberComboBox.SelectedIndex != -1)
                {
                    comboClientID.SelectedIndex = idNumberComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void firstNameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (firstNameComboBox.SelectedIndex != -1)
                {
                    comboClientID.SelectedIndex = firstNameComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void surnameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (surnameComboBox.SelectedIndex != -1)
                {
                    comboClientID.SelectedIndex = surnameComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void numberComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (numberComboBox.SelectedIndex != -1)
                {
                    comboClientID.SelectedIndex = numberComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void backControl_Click(object sender, EventArgs e)
        {
            try
            {
                this.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void changeStatus()
        {
            try
            {
                foreach (DataSet1.ScheduleRow row in dataSet1.Schedule.Rows)
                {
                    DateTime scheduleEnd = row.scheduleDate.Date + row.endTime;

                    if (scheduleEnd < DateTime.Now && row.Status != "Inactive")
                    {
                        row.Status = "Inactive";
                        transportTableAdapter.UpdateStatusToAvailable(row.TransportName);
                        employee_ScheduleTableAdapter.UpdateEmployeeScheduleStatus(row.scheduleID);
                        employeeTableAdapter.UpdateEmployeeStatus(Convert.ToInt32(employee_ScheduleTableAdapter.GetEmployeeIDByScheduleID(row.scheduleID)));
                    }
                }
                scheduleTableAdapter.Update(dataSet1.Schedule);
                employee_ScheduleTableAdapter.Update(dataSet1.Employee_Schedule);
                employeeTableAdapter.Update(dataSet1.Employee);
                transportTableAdapter.Update(dataSet1.Transport);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int InsertScheduleAndShift(SqlConnection conn, SqlTransaction tx, string beneficiaryName,
                                   TimeSpan start, TimeSpan end, int employeeID, string driverName)
        {
            const string sql = @"
        INSERT INTO dbo.Schedule
            (scheduleDate, startTime, endTime, Province, City, StreetName, Postal_Code, Status,
             CasketName, TransportName, PolicyTypeName, ClientName, BeneficiaryName)
        VALUES
            (@date, @start, @end, @province, @city, @street, @postal, 'Active',
             @casket, @transport, @policy, @client, @beneficiary);

        DECLARE @scheduleID int = CAST(SCOPE_IDENTITY() AS int);

        INSERT INTO dbo.Employee_Schedule
            (employeeID, scheduleID, shiftDate, shiftStartTime, shiftEndTime, driverName, Status)
        VALUES
            (@employeeID, @scheduleID, @shiftDate, @start, @end, @driver, 'Active');

        SELECT @scheduleID;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@date", scheduleTimePicker.Value.Date);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                cmd.Parameters.AddWithValue("@province", provinceComboBox.Text);
                cmd.Parameters.AddWithValue("@city", cityTextBox.Text);
                cmd.Parameters.AddWithValue("@street", streetTextBox.Text);
                cmd.Parameters.AddWithValue("@postal", postalCodeTextBox.Text);
                cmd.Parameters.AddWithValue("@casket", casketComboBox.Text);
                cmd.Parameters.AddWithValue("@transport", cmbTransport.Text);
                cmd.Parameters.AddWithValue("@policy", policyNameTxt.Text);
                cmd.Parameters.AddWithValue("@client", firstNameComboBox.Text + " " + surnameComboBox.Text);
                cmd.Parameters.AddWithValue("@beneficiary", (object)beneficiaryName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@employeeID", employeeID);
                cmd.Parameters.AddWithValue("@shiftDate", scheduleTimePicker.Value.Date.ToString());
                cmd.Parameters.AddWithValue("@driver", driverName);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (_isLoadingSchedule)
                    return;

                if (radioButton1.Checked)
                {
                    // Yes means the funeral is for the client.
                    benefComboBox.SelectedIndex = -1;
                }

                UpdateBeneficiaryControl();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (_isLoadingSchedule)
                    return;

                // No means the funeral is for a beneficiary.
                UpdateBeneficiaryControl();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}