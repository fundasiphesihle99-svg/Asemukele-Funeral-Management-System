using Asemukele_Management_and_Scheduling_System.DataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class Payment : Form
    {
        // Paste this inside your Form class (e.g., inside public partial class DashboardForm : Form)

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // WS_EX_COMPOSITED: Forces Windows to render all controls off-screen first 
                // in memory before drawing them smoothly to the screen all at once.
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        public Payment()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            try
            {
                this.clientTableAdapter.FillBy(this.dataSet11.Client);
                this.clientTableAdapter.FillBy(this.dataSet1.Client);
                this.paymentTableAdapter.Fill(this.dataSet1.Payment);
                this.WindowState = FormWindowState.Maximized;
                paymentDateTimePicker.Value = DateTime.Now;

                clientComboBox.SelectedIndex = -1;
                idNumberComboBox.SelectedIndex = -1;
                nameComboBox.SelectedIndex = -1;
                surnameComboBox.SelectedIndex = -1;
                numberComboBox.SelectedIndex = -1;
                methodComboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void paymentBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.paymentBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.dataSet1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void clientComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (clientComboBox.SelectedIndex != -1)
                {
                    int selectedNumber = Convert.ToInt16(clientComboBox.Text);

                    int policyTypeId = (int)policyTableAdapter.SelectPolicyTypeIDForPayment(selectedNumber);
                    amountTextBox.Text = policyTypeTableAdapter.SelectAmountForPayment(policyTypeId).ToString();

                    idNumberComboBox.SelectedIndex = clientComboBox.SelectedIndex;
                    nameComboBox.SelectedIndex = clientComboBox.SelectedIndex;
                    surnameComboBox.SelectedIndex = clientComboBox.SelectedIndex;
                    numberComboBox.SelectedIndex = clientComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void idNumberComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (idNumberComboBox.SelectedIndex != -1)
                {
                    clientComboBox.SelectedIndex = idNumberComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void nameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (nameComboBox.SelectedIndex != -1)
                {
                    clientComboBox.SelectedIndex = nameComboBox.SelectedIndex;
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
                    clientComboBox.SelectedIndex = surnameComboBox.SelectedIndex;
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
                    clientComboBox.SelectedIndex = numberComboBox.SelectedIndex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void paymentButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (clientComboBox.SelectedIndex != -1 || nameComboBox.SelectedIndex != -1 || surnameComboBox.SelectedIndex != -1 || methodComboBox.SelectedIndex != -1)
                {
                    decimal amount = Convert.ToDecimal(amountTextBox.Text);
                    DateTime date = paymentDateTimePicker.Value.Date;
                    string method = methodComboBox.Text;
                    int clientId = Convert.ToInt16(clientComboBox.Text);

                    paymentTableAdapter.InsertQuery(amount, date.ToString(), method, clientId);
                    this.paymentTableAdapter.Fill(dataSet1.Payment);

                    string receipt = "===============================" 
                        + "\n\tReceipt Number: " 
                        + "\n===============================\n"
                        + "\tASEMUKELE FUNERAL SERVICE\n"
                        + "\nClientID: " + clientId
                        + "\nID Number: " + clientTableAdapter.GetIDNumberByID(clientId)
                        + "\nClient Full Names: " + clientTableAdapter.GetNameByID(clientId) + " " + clientTableAdapter.GetSurnameByID(clientId)
                        + "\nPhone Number: " + clientTableAdapter.GetNumberByID(clientId)
                        + "\n\nPayment Date: " + date
                        + "\nAmount Paid: " + amount
                        + "\nPayment Method: " + method
                        + "\n\n==============================="
                        + "\n\tTHANK YOU FOR YOUR PAYMENT." 
                        + "\n===============================";

                    MessageBox.Show(receipt);
                    clientComboBox.SelectedIndex = -1;
                    idNumberComboBox.SelectedIndex = -1;
                    nameComboBox.SelectedIndex = -1;
                    surnameComboBox.SelectedIndex = -1;
                    numberComboBox.SelectedIndex = -1;
                    methodComboBox.SelectedIndex = -1;
                    amountTextBox.Clear();
                }
                else
                {
                    MessageBox.Show("Select all required fields");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchText = searchTextBox.Text.Trim();
                if (searchText != "")
                {
                    int clientID;
                    if (searchText.All(char.IsDigit) && searchText.Length == 10)
                    {
                        clientID = Convert.ToInt32(clientTableAdapter.GetIDByNumber(searchText));
                    }
                    else if (searchText.All(char.IsDigit) && searchText.Length != 10)
                    {
                        clientID = Convert.ToInt32(searchText);
                    }
                    else 
                    {
                        clientID = Convert.ToInt32(clientTableAdapter.GetIDByNameSurnameEmailIDNumber(searchText, searchText, searchText, searchText));
                    }
                    this.paymentTableAdapter.FillBySearch(this.dataSet1.Payment, clientID);
                }
                else
                {
                    this.paymentTableAdapter.Fill(this.dataSet1.Payment);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void displayReceiptButton_Click(object sender, EventArgs e)
        {
            try
            {
                int clientId = Convert.ToInt16(paymentDataGridView.CurrentRow.Cells[4].Value.ToString());
                decimal amount = Convert.ToDecimal(paymentDataGridView.CurrentRow.Cells[1].Value.ToString());
                DateTime date = Convert.ToDateTime(paymentDataGridView.CurrentRow.Cells[2].Value.ToString());
                string method = paymentDataGridView.CurrentRow.Cells[3].Value.ToString();

                string receipt = "==============================="
                    + "\n\tReceipt Number: "
                    + "\n===============================\n"
                    + "\tASEMUKELE FUNERAL SERVICE\n"
                    + "\nClientID: " + clientId
                    + "\nID Number: " + clientTableAdapter.GetIDNumberByID(clientId)
                    + "\nClient Full Names: " + clientTableAdapter.GetNameByID(clientId) + " " + clientTableAdapter.GetSurnameByID(clientId)
                    + "\nPhone Number: " + clientTableAdapter.GetNumberByID(clientId)
                    + "\n\nPayment Date: " + date
                    + "\nAmount Paid: " + amount
                    + "\nPayment Method: " + method
                    + "\n\n==============================="
                    + "\n\tTHANK YOU FOR YOUR PAYMENT."
                    + "\n===============================";

                MessageBox.Show(receipt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
