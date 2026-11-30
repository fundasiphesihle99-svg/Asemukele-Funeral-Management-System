
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Asemukele_Management_and_Scheduling_System.DataSet1TableAdapters;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Net;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class Form2 : Form
    {
       /* protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }*/
        public Form2()
        {
            InitializeComponent();


        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }


        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            // TODO: This line of code loads data into the 'dataSet1.PolicyType' table. You can move, or remove it, as needed.
            this.policyTypeTableAdapter.Fill(this.dataSet1.PolicyType);
            // TODO: This line of code loads data into the 'dataSet1.Beneficiary' table. You can move, or remove it, as needed.
            this.beneficiaryTableAdapter.Fill(this.dataSet1.Beneficiary);
            this.clientTableAdapter.FillBy(this.dataSet1.Client);
            // TODO: This line of code loads data into the 'dataSet1.Client' table. You can move, or remove it, as needed.
            //this.clientTableAdapter.FillBy(this.dataSet1.Client);

            tabControl1.Size = new Size(1280, 550);
            //groupBox1.Size = new Size(1280, 550);
            //clientDataGridView.Size = new Size(1000, 200);
            this.panel4.BackColor = Color.LightGray;
            lblStatus.Text = "";
            lblStatus.Visible = false;

            tabPage2.Enabled = false;
            tabPage3.Enabled = false;

            check();

        }
        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            // 1. Get the current TabPage being drawn
            TabPage currentPage = tabControl1.TabPages[e.Index];
            Rectangle tabBounds = tabControl1.GetTabRect(e.Index);

            // 2. Define your colors with different grey shades
            Color inactiveTabColor = Color.White;           // White for inactive
            Color activeTabColor = Color.FromArgb(211, 211, 211);  // LightGray for active
                                                                   // OR darker grey: Color.FromArgb(169, 169, 169);  // DarkGray

            Color textColor = Color.Black;

            // 3. Draw the background based on tab state
            if (e.State == DrawItemState.Selected)
            {
                // Active tab - Grey background
                using (Brush activeBrush = new SolidBrush(activeTabColor))
                {
                    e.Graphics.FillRectangle(activeBrush, tabBounds);
                }

                // Add a darker bottom border for active tab
                using (Pen accentPen = new Pen(Color.DimGray, 2))
                {
                    e.Graphics.DrawLine(accentPen,
                        tabBounds.Left, tabBounds.Bottom - 1,
                        tabBounds.Right, tabBounds.Bottom - 1);
                }
            }
            else
            {
                // Inactive tab - White background
                using (Brush inactiveBrush = new SolidBrush(inactiveTabColor))
                {
                    e.Graphics.FillRectangle(inactiveBrush, tabBounds);
                }

                // Add very light border for inactive tabs
                using (Pen borderPen = new Pen(Color.Gainsboro, 1))
                {
                    e.Graphics.DrawRectangle(borderPen, tabBounds);
                }
            }

            // 4. Draw the Tab text nicely centered
            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            using (Brush textBrush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(currentPage.Text, tabControl1.Font, textBrush, tabBounds, sf);
            }
        }




        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }


        private void firstNameBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Blocks invalid characters
            }
        }
        private void LastNameBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Prevent the character from being entered
            }
        }


        private void textBox13_KeyPressed(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

        }

        private void IDnumberBox_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }



        private void clientBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.clientBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet1);

        }

        private void fillByToolStripButton_Click_1(object sender, EventArgs e)
        {
            try
            {
                //this.clientTableAdapter.UpdateQuery(PhoneNumberBox.Text, EmailAddressBox.Text, HomeAddressBox.Text, (int)clientDataGridView.CurrentRow.Cells[0].Value);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }
        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.clientTableAdapter.FillBy(this.dataSet1.Client);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void searchByClientIDToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.clientTableAdapter.SearchByClientID(this.dataSet1.Client, int.Parse(textBox15.Text.Trim()));
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillBySurnameToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.clientTableAdapter.FillBySurname(this.dataSet1.Client, LastNameBox.Text);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }
        private void textBox15_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox15.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                this.clientTableAdapter.FillBy(this.dataSet1.Client);
                return;
            }

            // If numeric, search by ID
            if (int.TryParse(searchText, out int clientID))
            {
                this.clientTableAdapter.SearchByClientID(this.dataSet1.Client, clientID);
            }
            else
            {
                // Search by FirstName
                this.clientTableAdapter.SearchByClientName(this.dataSet1.Client, searchText);

                // If no results from FirstName, search by LastName
                if (this.dataSet1.Client.Rows.Count == 0)
                {
                    this.clientTableAdapter.FillBySurname(this.dataSet1.Client, searchText);
                }
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            /*
            if (clientDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a client to archive.", "No Selection",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clientID = (int)clientDataGridView.CurrentRow.Cells[0].Value;
            string clientName = clientDataGridView.CurrentRow.Cells[1].ToString() + " " +
                                clientDataGridView.CurrentRow.Cells[2].ToString();

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to archive {clientName}?",
                "Confirm Archive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Update status to "Inactive" (string value)
                    this.clientTableAdapter.UpdateStatus("Inactive", clientID);

                    // Refresh to show only active clients
                    this.clientTableAdapter.FillByActive(this.dataSet1.Client);

                    MessageBox.Show($"Client '{clientName}' archived successfully.",
                                   "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error archiving client: " + ex.Message);
                }
            }
            */
            if (clientDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a client to archive.", "No Selection",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get client information using column names
                int clientID = Convert.ToInt32(clientDataGridView.CurrentRow.Cells[0].Value);
                string clientFirstName = clientDataGridView.CurrentRow.Cells[1].Value.ToString();
                string clientLastName = clientDataGridView.CurrentRow.Cells[2].Value.ToString();
                string fullClientName = $"{clientFirstName} {clientLastName}";

                // Confirm archive with user
                DialogResult result = MessageBox.Show(
                    $"Archive client: {fullClientName} (ID: {clientID})?\n\n" +
                    "The client will be marked as inactive but not permanently deleted.",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Update status to "Inactive"
                    this.clientTableAdapter.UpdateStatus("Inactive", clientID);

                    // Refresh to show only active clients
                    this.clientTableAdapter.FillByActive(this.dataSet1.Client);

                    MessageBox.Show($"Client '{fullClientName}' (ID: {clientID}) has been archived successfully.",
                                   "Archive Successful",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error archiving client: {ex.Message}",
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (clientDataGridView.CurrentRow.Cells[0].Value == null ||
                clientDataGridView.CurrentRow.Cells[1].Value == null ||
                clientDataGridView.CurrentRow.Cells[2].Value == null ||
                clientDataGridView.CurrentRow.Cells[3].Value == null ||
                clientDataGridView.CurrentRow.Cells[4].Value == null ||
                clientDataGridView.CurrentRow.Cells[5].Value == null ||
                clientDataGridView.CurrentRow.Cells[6].Value == null ||
                clientDataGridView.CurrentRow.Cells[7].Value == null ||
                clientDataGridView.CurrentRow.Cells[8].Value == null ||
                clientDataGridView.CurrentRow.Cells[9].Value == null ||
                clientDataGridView.CurrentRow.Cells[10].Value == null ||
                clientDataGridView.CurrentRow.Cells[11].Value == null
                )

            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }
            else
            {
                try
                {
                    clientBindingSource.EndEdit();
                    clientTableAdapter.Update(dataSet1.Client);
                    MessageBox.Show("Record updated successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);

                }
            }
            //MessageBox.Show("Client updated successful.");
        }
        //Everything for beneficiary be here
        private void textBox7_TextChanged_1(object sender, EventArgs e)
        {
            string firstName = textBox7.Text;
            int count = 0;
            foreach (char c in firstName)
            {
                if (!char.IsLetter(c))
                {
                    count++;
                }
            }
            if (count != 0)
            {
                MessageBox.Show("Please enter only letters for the first name.");
            }

        }
        private void textBox9_TextChanged(object sender, EventArgs e)
        {
            string lastName = textBox9.Text;
            int count = 0;
            foreach (char c in lastName)
            {
                if (!char.IsLetter(c))
                {
                    count++;
                }
            }
            if (count != 0)
            {
                MessageBox.Show("Please enter only letters for the last name.");
            }

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {
            //validate id number
            string idNumber = textBox10.Text;

            if (idNumber.Length == 13 && idNumber.All(char.IsDigit) && ValidateSACheckDigit(idNumber))
            {
                // Extract date components
                int yy = int.Parse(idNumber.Substring(0, 2));
                int mm = int.Parse(idNumber.Substring(2, 2));
                int dd = int.Parse(idNumber.Substring(4, 2));

                // Determine century
                int currentYY = DateTime.Today.Year % 100;
                int fullYear = yy <= currentYY ? 2000 + yy : 1900 + yy;

                // Get birth date
                DateTime birthDate = new DateTime(fullYear, mm, dd);

                // Get gender (digits 7-10, indices 6-9)
                int genderNumber = int.Parse(idNumber.Substring(6, 4));
                string gender = genderNumber >= 5000 ? "Male" : "Female";

                // Get citizenship status (digit 11, index 10)
                string citizenshipStatus = idNumber[10] == '0' ? "South African Citizen" : "Permanent Resident";

                // Display all information
                lbl.Text = $"DOB: {birthDate:yyyy-MM-dd} | Gender: {gender} | Status: {citizenshipStatus}";
                lbl.ForeColor = System.Drawing.Color.Green;
            }
            else if (idNumber.Length == 13 && idNumber.All(char.IsDigit))
            {
                lbl.Text = "Invalid SA ID - Check digit failed";
                lbl.ForeColor = System.Drawing.Color.Red;
            }
            else if (idNumber.Length > 0)
            {
                lbl.Text = "Invalid SA ID - Must be 13 digits";
                lbl.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                lbl.Text = "";
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                this.beneficiaryTableAdapter.Fill(this.dataSet1.Beneficiary);
                return;
            }

            // If numeric, search by ID
            if (int.TryParse(searchText, out int clientID))
            {
                this.beneficiaryTableAdapter.SearchByBeneficiaryID(this.dataSet1.Beneficiary, clientID);
            }
            else
            {
                // Search by FirstName
                this.beneficiaryTableAdapter.SearchByFirstName(this.dataSet1.Beneficiary, searchText);

                // If no results from FirstName, search by LastName
                if (this.dataSet1.Client.Rows.Count == 0)
                {
                    this.beneficiaryTableAdapter.SearchByBeneficiarySurname(this.dataSet1.Beneficiary, searchText);
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            // Check if a beneficiary is selected
            if (beneficiaryDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a beneficiary to archive.", "No Selection",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get beneficiary information using EXACT COLUMN NAMES (not cell indices)
                int beneficiaryID = Convert.ToInt32(beneficiaryDataGridView.CurrentRow.Cells[0].Value);
                string beneficiaryFirstName = beneficiaryDataGridView.CurrentRow.Cells[1].Value.ToString();
                string beneficiaryLastName = beneficiaryDataGridView.CurrentRow.Cells[2].Value.ToString();
                string fullBeneficiaryName = $"{beneficiaryFirstName} {beneficiaryLastName}";

                // Confirm archive with user - showing ALL details
                DialogResult result = MessageBox.Show(
                    $"Archive Beneficiary Details:\n\n" +
                    $"• Name: {beneficiaryFirstName} {beneficiaryLastName}\n" +
                    $"• Beneficiary ID: {beneficiaryID}\n\n" +
                    $"The beneficiary will be marked as inactive but not permanently deleted.\n\n" +
                    $"Are you sure you want to archive this beneficiary?",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Update status to "Inactive" instead of deleting
                    this.beneficiaryTableAdapter.UpdateStatus("Inactive", beneficiaryID);

                    // Refresh the grid to show only active beneficiaries
                    RefreshBeneficiaryGridAfterArchive();

                    // Show success message with all details
                    MessageBox.Show($"Beneficiary Successfully Archived:\n\n" +
                                   $"• Name: {beneficiaryFirstName} {beneficiaryLastName}\n" +
                                   $"• Beneficiary ID: {beneficiaryID}\n\n" +
                                   $"The beneficiary has been marked as inactive.",
                                   "Archive Successful",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error archiving beneficiary: {ex.Message}",
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        // Helper method to refresh beneficiary grid after archive
        private void RefreshBeneficiaryGridAfterArchive()
        {
            // Get the current client ID if a client is selected
            if (clientDataGridView.CurrentRow != null)
            {
                int currentClientID = Convert.ToInt32(clientDataGridView.CurrentRow.Cells["Client_ID"].Value);
                // Load only active beneficiaries for this client
                this.beneficiaryTableAdapter.FillByActiveClientID(this.dataSet1.Beneficiary, currentClientID);
            }
            else
            {
                // Load all active beneficiaries
                this.beneficiaryTableAdapter.FillByActive(this.dataSet1.Beneficiary);
            }
        }
        //add beneficiary grid view
        int countBenAdded = 0;


        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox7.Text) || string.IsNullOrWhiteSpace(textBox9.Text) || string.IsNullOrWhiteSpace(textBox10.Text))
            {
                MessageBox.Show("Please fill all the required spaces");
                return;
            }

            // Get max ClientID directly from the DataSet
            int lastClientID = 0;

            if (this.dataSet1.Client.Rows.Count > 0)
            {
                // Get the last row's ClientID
                lastClientID = Convert.ToInt32(this.dataSet1.Client.Rows[this.dataSet1.Client.Rows.Count - 1]["Client_ID"]);
            }
            else
            {
                MessageBox.Show("Please add a client first before adding beneficiaries");
                return;
            }

            // Get current count of beneficiaries for this client from the database
            int countBenAdded = GetBeneficiaryCountForClient(lastClientID);

            if (countBenAdded < 13) // Use < 13 so max is 13 (0-12 = 13 beneficiaries)
            {
                try
                {
                    this.beneficiaryTableAdapter.InsertQuery(textBox7.Text, textBox9.Text, textBox10.Text, lastClientID, "Active");

                    MessageBox.Show($"✓ Beneficiary added successfully. ({countBenAdded + 1}/13 beneficiaries)");

                    // Refresh the beneficiary grid
                    this.dataSet1.Beneficiary.Clear();
                    this.beneficiaryTableAdapter.FillByClientID(this.dataSet1.Beneficiary, lastClientID);

                    // Clear textboxes
                    textBox7.Clear();
                    textBox9.Clear();
                    textBox10.Clear();

                    // Enable Policy tab and move user


                    // Optional: Disable add button if limit reached
                    if (countBenAdded + 1 >= 13)
                    {
                        button4.Enabled = false;
                        button4.Text = "Max Beneficiaries Reached (13)";
                        // Enable Policy tab and move user
                        tabPage3.Enabled = true;
                        tabControl1.SelectedTab = tabPage3;
                    }
                }
                catch (Exception ex)
                {
                    lblInfoStatus.Text = "✗ Error saving beneficiary.";
                    lblInfoStatus.ForeColor = Color.Red;
                    lblInfoStatus.Visible = true;
                    MessageBox.Show("Error saving data: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Maximum of 13 beneficiaries reached. Cannot add more.");
                // Enable Policy tab and move user
                tabPage3.Enabled = true;
                tabControl1.SelectedTab = tabPage3;
                button4.Enabled = false;
                //button4.Text = "Max Beneficiaries Reached (13)";
            }
        }

        // Helper method to get beneficiary count for a specific client
        private int GetBeneficiaryCountForClient(int clientID)
        {
            // Count from the DataSet
            DataRow[] beneficiaries = this.dataSet1.Beneficiary.Select($"ClientID = {clientID}");
            return beneficiaries.Length;
        }
        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void packComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (packComboBox.SelectedIndex != -1)
            {
                DataRowView row = (DataRowView)packComboBox.SelectedItem;

                packRichTextBox.Text = row["description"].ToString();


            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void userControl11_Load_1(object sender, EventArgs e)
        {

        }

        private void userControl11_Load_2(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void clientDataGridView_DataError(object Sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Fill all required spaces in the table");
            e.ThrowException = false;
        }
        private void beneficiaryDataGridView_DataError(object Sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Fill all required spaces in the table");
            e.ThrowException = false;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //use this combo box for the user to be able to choose the province from the list of provinces in South Africa and then save that to the database when they click the add client button. You can use the selected index of the combo box to determine which province was selected and then save that to the database accordingly.
        }

        private void EmailAddressBox_TextChanged(object sender, EventArgs e)
        {
            //
        }

        private void RecrutersSurname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void CityBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void Postal_CodeBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Street_NameBox_TextChanged(object sender, EventArgs e)
        {
            foreach (char c in Street_NameBox.Text)
            {
                if (!char.IsLetterOrDigit(c) && c != ' ' && c != '-')
                {
                    MessageBox.Show("Street name can only contain letters, numbers, spaces, and hyphens.");
                    Street_NameBox.Clear();
                    Street_NameBox.Focus();
                    break;
                }
            }

        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Prevent the character from being entered
            }

        }

        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Prevent the character from being entered
            }

        }

        private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void RecrutersName_TextChanged(object sender, EventArgs e)
        {
            string recrutersName = RecrutersName.Text;
            int count = 0;
            foreach (char c in recrutersName)
            {
                if (!char.IsLetter(c))
                {
                    count++;
                }
            }
            if (count != 0)
            {
                MessageBox.Show("Please enter only letters for the Recruiters Name.");
            }
        }

        private void RecrutersSurname_TextChanged_1(object sender, EventArgs e)
        {
            string recrutersSurname = RecrutersSurname.Text;
            int count = 0;
            foreach (char c in recrutersSurname)
            {
                if (!char.IsLetter(c))
                {
                    count++;
                }
            }
            if (count != 0)
            {
                MessageBox.Show("Please enter only letters for the Recruiters Surname.");
            }
        }
        private void firstNameBox_TextChanged(object sender, EventArgs e)
        {
            string firstName = firstNameBox.Text;
            int count = 0;
            foreach (char c in firstName)
            {
                if (!char.IsLetter(c))
                {
                    count++;
                }
            }
            if (count != 0)
            {
                MessageBox.Show("Please enter only letters for the first name.");
            }
        }
        private void LastNameBox_TextChanged(object sender, EventArgs e)
        {
            string lastName = LastNameBox.Text;
            int count = 0;
            foreach (char c in lastName)
            {
                if (!char.IsLetter(c))
                {
                    count++;
                }

            }
            if (count != 0)
            {
                MessageBox.Show("Please enter only letters for the last name.");
            }
        }



        // 2. TextChanged - For complete validation and paste handling
        private void PhoneNumberBox_TextChanged(object sender, EventArgs e)
        {
            string phoneNumber = PhoneNumberBox.Text.Trim();

            // Check if length exceeds 10 digits
            if (phoneNumber.Length > 10)
            {
                MessageBox.Show("Phone number cannot exceed 10 digits.", "Invalid Length", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PhoneNumberBox.Text = phoneNumber.Substring(0, 10);
                PhoneNumberBox.SelectionStart = PhoneNumberBox.Text.Length;
                return;
            }

            // Check if all characters are digits
            foreach (char c in phoneNumber)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("South African phone numbers can only contain digits (0-9).", "Invalid Character", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    PhoneNumberBox.Focus();
                    return;
                }
            }

            // Check if exactly 10 digits
            if (phoneNumber.Length == 10)
            {
                // Check if starts with 0
                if (!phoneNumber.StartsWith("0"))
                {
                    MessageBox.Show("South African phone numbers must start with 0.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    PhoneNumberBox.Focus();
                    return;
                }
            }
            else if (phoneNumber.Length > 0 && phoneNumber.Length < 10)
            {
                // User is still typing, don't show error yet
                return;
            }
        }
        private void IDnumberBox_TextChanged_1(object sender, EventArgs e)
        {
            //validate id number
            string idNumber = IDnumberBox.Text;
            try
            {
                if (idNumber.Length == 13 && idNumber.All(char.IsDigit) && ValidateSACheckDigit(idNumber))
                {
                    // Extract date components
                    int yy = int.Parse(idNumber.Substring(0, 2));
                    int mm = int.Parse(idNumber.Substring(2, 2));
                    int dd = int.Parse(idNumber.Substring(4, 2));

                    // Determine century
                    int currentYY = DateTime.Today.Year % 100;
                    int fullYear = yy <= currentYY ? 2000 + yy : 1900 + yy;

                    // Get birth date
                    DateTime birthDate = new DateTime(fullYear, mm, dd);

                    // Get gender (digits 7-10, indices 6-9)
                    int genderNumber = int.Parse(idNumber.Substring(6, 4));
                    string gender = genderNumber >= 5000 ? "Male" : "Female";

                    // Get citizenship status (digit 11, index 10)
                    string citizenshipStatus = idNumber[10] == '0' ? "South African Citizen" : "Permanent Resident";

                    // Display all information
                    lblInfoStatus.Text = $"DOB: {birthDate:yyyy-MM-dd} | Gender: {gender} | Status: {citizenshipStatus}";
                    lblInfoStatus.ForeColor = System.Drawing.Color.Green;
                }
                else if (idNumber.Length == 13 && idNumber.All(char.IsDigit))
                {
                    lblInfoStatus.Text = "Invalid SA ID - Check digit failed";
                    lblInfoStatus.ForeColor = System.Drawing.Color.Red;
                }
                else if (idNumber.Length > 0)
                {
                    lblInfoStatus.Text = "Invalid SA ID - Must be 13 digits";
                    lblInfoStatus.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblInfoStatus.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message);
            }
        }

        private bool ValidateSACheckDigit(string idNumber)
        {
            // Step 1: Sum digits in odd positions (1,3,5,7,9,11) - indices 0,2,4,6,8,10
            int oddSum = 0;
            for (int i = 0; i <= 10; i += 2)
            {
                oddSum += idNumber[i] - '0';
            }

            // Step 2: Process even positions (2,4,6,8,10,12) - indices 1,3,5,7,9,11
            int evenSum = 0;
            for (int i = 1; i <= 11; i += 2)
            {
                int digit = idNumber[i] - '0';
                int doubled = digit * 2;
                evenSum += (doubled / 10) + (doubled % 10);
            }

            // Step 3: Add sums
            int total = oddSum + evenSum;

            // Step 4: Calculate check digit
            int calculatedCheckDigit = (10 - (total % 10)) % 10;

            // Step 5: Compare with actual check digit (position 13, index 12)
            int actualCheckDigit = idNumber[12] - '0';

            return calculatedCheckDigit == actualCheckDigit;
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            // 1. Properly check if any of the required spaces are actually empty text strings
            if (string.IsNullOrWhiteSpace(firstNameBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneNumberBox.Text) ||
                string.IsNullOrWhiteSpace(CityBox.Text) ||
                string.IsNullOrWhiteSpace(Postal_CodeBox.Text) ||
                comboBox2.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(Street_NameBox.Text))
            {
                MessageBox.Show("Please fill all the required spaces");
                return; // Stops the execution here so it doesn't save empty fields
            }

            // 2. Gather your data from the textboxes
            string firstName = firstNameBox.Text;
            string lastName = LastNameBox.Text;

            string phoneNumber = PhoneNumberBox.Text.Trim();
            string[] validPrefixes =
           {
          "060","061","062","063","064","065","066","067","068","071","072",
          "073","074","076","078","079","081","082","083","084",
          "031","032","033","034","035","036","039",
          "010","011","012","013","014","015","016","017","018"
        };

            bool valid = validPrefixes.Any(phoneNumber.StartsWith);

            if (!valid)
            {
                MessageBox.Show("Please enter a valid South African phone number.");
                PhoneNumberBox.Focus();
                return;
            }
            if(phoneNumber.Length < 10)
            {
                MessageBox.Show("Phone number must be EXACTLY 10 digits long.");
                PhoneNumberBox.Focus();
                return;
            }
            string emailAddress = EmailAddressBox.Text.Trim();

            if (!Regex.IsMatch(emailAddress, @"^[A-Za-z0-9._%+-]+@gmail\.com$"))
            {
                MessageBox.Show("Please enter a valid Gmail address.");
                EmailAddressBox.Focus();
                return;
            }

            string idNumber = IDnumberBox.Text.Trim();

            string recrutersName = RecrutersName.Text.Trim();

            string recrutersSurname = RecrutersSurname.Text.Trim();

            string city = CityBox.Text.Trim();


            string postalCode = Postal_CodeBox.Text.Trim();
            if (postalCode.Length != 4)
            {
                MessageBox.Show("Postal code must contain exactly 4 digits.");
                Postal_CodeBox.Focus();
                return;
            }
            //string province = comboBox2.SelectedItem.ToString();
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a province.");
                comboBox2.Focus();
                return;
            }

            string province = comboBox2.Text;

            string street = Street_NameBox.Text;

            try
            {
                // Save client
                this.clientTableAdapter.InsertQuery(firstName, lastName, phoneNumber,
                    emailAddress, idNumber, recrutersName, recrutersSurname,
                    city, postalCode, province, street, "Active");
                // Show success message
                MessageBox.Show("✓Client added successful!, Proceed to Beneficiaries.");


                // Refresh grid
                this.dataSet1.Client.Clear();
                this.clientTableAdapter.FillBy(this.dataSet1.Client);
                // Enable Beneficiaries tab
                tabPage2.Enabled = true;

                // Move user to Beneficiaries tab
                tabControl1.SelectedTab = tabPage2;


                // Clear fields
                firstNameBox.Clear();
                LastNameBox.Clear();
                PhoneNumberBox.Clear();
                EmailAddressBox.Clear();
                IDnumberBox.Clear();
                RecrutersName.Clear();
                RecrutersSurname.Clear();
                CityBox.Clear();
                Postal_CodeBox.Clear();
                comboBox2.SelectedIndex = -1;
                Street_NameBox.Clear();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Error saving client.";
                lblStatus.ForeColor = Color.Red;
                lblStatus.Visible = true;

                MessageBox.Show("Error saving data: " + ex.Message);
            }






        }
        //update beneficiary
        private void button6_Click(object sender, EventArgs e)
        {
            if (beneficiaryDataGridView.CurrentRow.Cells[1].Value == null ||
                beneficiaryDataGridView.CurrentRow.Cells[2].Value == null ||
                beneficiaryDataGridView.CurrentRow.Cells[3].Value == null
               )

            {
                MessageBox.Show("Please fill the empty spaces");
                return;
            }
            else
            {
                try
                {
                    beneficiaryBindingSource.EndEdit();
                    beneficiaryTableAdapter.Update(dataSet1.Beneficiary);
                    MessageBox.Show("Record updated successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);

                }
            }
            // MessageBox.Show("Beneficiary updated successful.");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int beneficiaryCount = this.dataSet1.Beneficiary.Rows.Count;

            if (beneficiaryCount == 0)
            {
                MessageBox.Show("Please add at least one beneficiary before proceeding to Policy Packages.",
                                "No Beneficiaries", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Enable Policy tab and move
            tabPage3.Enabled = true;
            tabControl1.SelectedTab = tabPage3;

           // lblInfoStatus.Text = $"Moving to Policy Packages with {beneficiaryCount} beneficiary/beneficiaries.";
           // lblInfoStatus.ForeColor = Color.Blue;
        }

        private void beneficiaryDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void clientDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void restoreClient_Click(object sender, EventArgs e)
        {
            if (clientDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a client to restore.");
                return;
            }

            int clientID = (int)clientDataGridView.CurrentRow.Cells[0].Value;
            string clientName = clientDataGridView.CurrentRow.Cells[1].ToString() + " " +
                                clientDataGridView.CurrentRow.Cells[2].ToString();

            DialogResult result = MessageBox.Show(
                $"Restore client '{clientName}'?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Update status back to "Active"
                    this.clientTableAdapter.UpdateStatus("Active", clientID);

                    // Refresh the grid
                    this.clientTableAdapter.FillByActive(this.dataSet1.Client);

                    MessageBox.Show("Client restored successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error restoring client: " + ex.Message);
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Check if a beneficiary is selected
            if (beneficiaryDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a beneficiary to restore.", "No Selection",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get beneficiary information using EXACT COLUMN NAMES (not cell numbers)
                int beneficiaryID = Convert.ToInt32(beneficiaryDataGridView.CurrentRow.Cells[0].Value);
                string beneficiaryFirstName = beneficiaryDataGridView.CurrentRow.Cells[1].Value.ToString();
                string beneficiaryLastName = beneficiaryDataGridView.CurrentRow.Cells[2].Value.ToString();
                string fullBeneficiaryName = $"{beneficiaryFirstName} {beneficiaryLastName}";

                // Confirm restore with user
                DialogResult result = MessageBox.Show(
                    $"Restore beneficiary: {fullBeneficiaryName} (ID: {beneficiaryID})?\n\n" +
                    "This will make the beneficiary active again.",
                    "Confirm Restore",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Update status back to "Active"
                    this.beneficiaryTableAdapter.UpdateStatus("Active",beneficiaryID);

                    // Refresh the grid
                    RefreshBeneficiaryGridAfterArchive();

                    MessageBox.Show($"Beneficiary '{fullBeneficiaryName}' (ID: {beneficiaryID}) has been restored successfully.",
                                   "Restore Successful",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error restoring beneficiary: {ex.Message}",
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnRegisterClient_Click(object sender, EventArgs e)
        {
            // Step 1: Validate that a client is selected in the DataGridView
            if (clientDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a client from the Clients tab first.",
                               "No Client Selected",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            // Step 2: Get the selected client's information from the DataGridView
            int selectedClientID = 0;
            string clientName = "";
            string clientSurname = "";
            string emailAddress = "";

            try
            {
                selectedClientID = Convert.ToInt32(this.dataSet1.Client.Rows[this.dataSet1.Client.Rows.Count - 1]["Client_ID"]);
                clientName = (string)this.dataSet1.Client.Rows[this.dataSet1.Client.Rows.Count - 1]["Client_Name"];
                clientSurname = (string)(this.dataSet1.Client.Rows[this.dataSet1.Client.Rows.Count - 1]["Client_Surname"]);
                emailAddress = (string)this.dataSet1.Client.Rows[this.dataSet1.Client.Rows.Count - 1]["Email_Address"];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading client data: {ex.Message}",
                               "Data Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
                return;
            }

            // Step 3: Validate Policy Package selection from Tab 3
            if (packComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a valid Policy Package from Tab 3 before saving.",
                               "Selection Required",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            // Step 4: Determine Policy Type ID and details based on selected package
            int selectedPolicyTypeID = 0;
            string selectedPlanText = "";
            decimal monthlyAmount = 0;

            if (packComboBox.SelectedItem is DataRowView rowView)
            {
                selectedPolicyTypeID = Convert.ToInt32(rowView["policyTypeID"]);
                selectedPlanText = rowView["typeName"].ToString();
                monthlyAmount = Convert.ToDecimal(rowView["monthlyAmount"]);
            }
            else
            {
                // Fallback if not using DataRowView
                selectedPlanText = packComboBox.SelectedItem.ToString().Trim().ToUpper();

                if (selectedPlanText.Contains("PLAN A"))
                {
                    selectedPolicyTypeID = 1;
                    monthlyAmount = 100.00M;
                }
                else if (selectedPlanText.Contains("PLAN B"))
                {
                    selectedPolicyTypeID = 2;
                    monthlyAmount = 180.00M;
                }
                else if (selectedPlanText.Contains("PLAN C"))
                {
                    selectedPolicyTypeID = 3;
                    monthlyAmount = 220.00M;
                }
                else if (selectedPlanText.Contains("PLAN D"))
                {
                    selectedPolicyTypeID = 4;
                    monthlyAmount = 370.00M;
                }
            }

            if (selectedPolicyTypeID == 0)
            {
                MessageBox.Show("Invalid policy plan selected. Please choose Plan A, B, C, or D.",
                               "Invalid Selection",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            // Step 5: Check if client already has an active policy (optional validation)
            DialogResult confirmResult = MessageBox.Show(
                $"Register Policy for:\n\n" +
                $"Client: {clientName} {clientSurname}\n" +
                $"Client ID: {selectedClientID}\n" +
                $"Selected Plan: {selectedPlanText}\n" +
                $"Monthly Premium: R{monthlyAmount:F2}\n\n" +
                $"Proceed with policy registration?",
                "Confirm Policy Registration",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            // Step 6: Database connection string
            string connString = @"Data Source=146.230.177.46;Persist Security Info=True;User ID=GroupWst19;Password=ngjb8;Encrypt=True;TrustServerCertificate=True";

            bool registrationSuccess = false;
            int newPolicyID = 0;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Insert ONLY into Policy table for the selected existing client
                    string insertPolicyQuery = @"
                INSERT INTO Policy (clientID, policyTypeID, PolicyStatus, Registration_Date)
                VALUES (@ClientID, @PolicyTypeID, 'Waiting Period', GETDATE());
                SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmdPolicy = new SqlCommand(insertPolicyQuery, conn))
                    {
                        cmdPolicy.Parameters.AddWithValue("@ClientID", selectedClientID);
                        cmdPolicy.Parameters.AddWithValue("@PolicyTypeID", selectedPolicyTypeID);

                        newPolicyID = Convert.ToInt32(cmdPolicy.ExecuteScalar());
                    }

                    registrationSuccess = true;
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Database Error: {sqlEx.Message}\n\n" +
                                   $"Please check if client ID {selectedClientID} exists in the Client table.",
                                   "SQL Error",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                    registrationSuccess = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}",
                                   "Registration Error",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                    registrationSuccess = false;
                }
            }

            // Step 7: Show success message with client details
            if (registrationSuccess)
            {
                MessageBox.Show($"✓ POLICY REGISTRATION SUCCESSFUL ✓\n\n" +
                               $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                               $"\nASEMUKELE FUNERAL SERVICE\n\n" +
                               $"CLIENT INFORMATION:\n" +
                               $"• Client ID: {selectedClientID}\n" +
                               $"• Name: {clientName} {clientSurname}\n\n" +
                               $"POLICY INFORMATION:\n" +
                               $"• Policy ID: {newPolicyID}\n" +
                               $"• Plan: {selectedPlanText}\n" +
                               $"• Monthly Premium: R{monthlyAmount:F2}\n" +
                               $"• Status: Waiting Period\n" +
                               $"• Registration Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                               $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                               $"Policy has been successfully registered.",
                               "Registration Successful",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);

                string emailBody =  $"Dear {clientName} {clientSurname},\n\n" +$"Your policy has been successfully registered.\n\n" +$"Policy ID: {newPolicyID}\n" +
                                    $"Plan: {selectedPlanText}\n" +
                                    $"Monthly Premium: R{monthlyAmount:F2}\n" +
                                    $"Status: Waiting Period\n" +
                                    $"Registration Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" +
                                    $"Thank you for choosing Asemukele Funeral Service.";

                SendReceiptEmail(emailAddress, "Policy Registration Confirmation", emailBody);
                // Clear the policy selection for next registration
                packComboBox.SelectedIndex = -1;
                packRichTextBox.Clear();

                // Optional: Refresh any policy list if you have one
                // RefreshPolicyDataGridView();

                // Optional: Stay on same tab or move back to client tab
                tabControl1.SelectedTab = tabPage1;
            }
        }

        private void label88_Click(object sender, EventArgs e)
        {

        }
        private void check()
        {

            foreach (DataSet1.ClientRow row in dataSet1.Client)
            {

                if (paymentTableAdapter1.getLastPaymentDateById(row.Client_ID) != null)
                {

                    DateTime startDate = (DateTime)paymentTableAdapter1.getLastPaymentDateById(row.Client_ID);
                    DateTime endDate = DateTime.Now;

                    int monthsBetween = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month);

                    if (monthsBetween >= 3)
                    {
                        policyTableAdapter1.UpdateStatusByClientID(row.Client_ID); 
                    }
                }
                if (paymentTableAdapter1.getMonthCounts(row.Client_ID) >= 3)
                {
                    policyTableAdapter1.UpdatePolicyToActive(row.Client_ID);
                }

            }
        }
        private void SendReceiptEmail(string toAddress, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(toAddress))
            {
                MessageBox.Show("Policy saved, but client has no email address on file — receipt not sent.",
                               "Email Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress("vumanimakhoba8@gmail.com", "Asemukele Funeral Service");
                    mail.To.Add(toAddress);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(
                            "vumanimakhoba8@gmail.com",
                            "asmdmbddklbvepjh"); // no spaces
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Policy saved, but email could not be sent: {ex.Message}",
                               "Email Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void clientDataGridView_DataError_1(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Fill All Required Fields.");
        }

        private void beneficiaryDataGridView_DataError_1(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Fill All Required Fields.");
        }
    }
}