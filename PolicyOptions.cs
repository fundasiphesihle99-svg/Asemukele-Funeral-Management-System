using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class PolicyOptions : Form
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
        public PolicyOptions()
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

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                this.policyTypeTableAdapter.Fill(this.dataSet1.PolicyType);
                this.WindowState = FormWindowState.Maximized;
                policyComboBox.SelectedIndex = -1;
                yesRadioButton.Checked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void policyTypeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.policyTypeBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.dataSet1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void yesRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (yesRadioButton.Checked)
                {
                    policyComboBox.Enabled = false;
                    policyNameTextBox.Enabled = true;
                    DescriptionGroupBox.Enabled = true;
                    addButton.Enabled = true;
                    updateButton.Enabled = false;
                    deleteButton.Enabled = false;

                    policyNameTextBox.Clear();
                    richTextBox.Clear();
                    amountTextBox.Clear();
                    policyComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void noRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (noRadioButton.Checked)
                {
                    policyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

                    policyComboBox.Enabled = true;
                    DescriptionGroupBox.Enabled = false;
                    addButton.Enabled = false;
                    policyNameTextBox.Enabled = false;
                    policyComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(policyNameTextBox.Text) || !string.IsNullOrEmpty(richTextBox.Text) || !string.IsNullOrEmpty(amountTextBox.Text))
                {
                    policyTypeTableAdapter.InsertQuery(policyNameTextBox.Text, richTextBox.Text, Convert.ToDecimal(amountTextBox.Text));
                    this.policyTypeTableAdapter.Fill(this.dataSet1.PolicyType);

                    policyComboBox.SelectedIndex = -1;

                    MessageBox.Show("Policy Added");

                    policyNameTextBox.Clear();
                    richTextBox.Clear();
                    amountTextBox.Clear();
                }
                else
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        DataRowView row;
        private void updateButton_Click(object sender, EventArgs e)
        {
            try
            {
                string amountText = amountTextBox.Text.Trim();
                if (amountText != "")
                {
                    string name = row["typeName"].ToString();
                    decimal amount = Convert.ToDecimal(amountTextBox.Text);

                    policyTypeTableAdapter.UpdateQuery(amount, name);
                    policyTypeTableAdapter.Fill(this.dataSet1.PolicyType);

                    MessageBox.Show("Policy Updated!");

                    policyNameTextBox.Clear();
                    richTextBox.Clear();
                    amountTextBox.Clear();
                }
                else
                {
                    MessageBox.Show("Please enter a valid amount.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                string name = row["typeName"].ToString();

                policyTypeTableAdapter.DeleteQuery(name);
                policyTypeTableAdapter.Fill(this.dataSet1.PolicyType);

                policyComboBox.SelectedIndex = -1;

                MessageBox.Show("Policy Deleted!");

                policyNameTextBox.Clear();
                richTextBox.Clear();
                amountTextBox.Clear();

                deleteButton.Enabled = false;
                updateButton.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void policyComboBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (policyComboBox.SelectedIndex != -1)
                {
                    row = (DataRowView)policyComboBox.SelectedItem;

                    policyNameTextBox.Text = row["typeName"].ToString();
                    amountTextBox.Text = row["monthlyAmount"].ToString();
                    richTextBox.Text = row["description"].ToString();

                    deleteButton.Enabled = true;
                    updateButton.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}