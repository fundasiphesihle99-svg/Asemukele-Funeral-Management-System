using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Asemukele_Management_and_Scheduling_System.DataSet1TableAdapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.Mail;
using System.Net;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class Form5 : Form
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
        private bool isUpdateMode = false;
        private AddSchedule AddSchedule;
        public Form5()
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

        private void Form5_Load(object sender, EventArgs e)
        {
            try
            {
                this.WindowState = FormWindowState.Maximized;
                this.scheduleTableAdapter.Fill(this.dataSet1.Schedule);
                AddSchedule = new AddSchedule();
                AddSchedule.Visible = false;
                panel1.Controls.Add(AddSchedule);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void scheduleBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.scheduleBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.dataSet1);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                isUpdateMode = false;
                AddSchedule.Visible = true;
                AddSchedule.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
               scheduleBindingSource.EndEdit(); 
               scheduleTableAdapter.Update(dataSet1.Schedule);  
               MessageBox.Show("Schedule updated successfully.");   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void scheduleDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            try
            {
                MessageBox.Show("Fill all Spaces");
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
                    int clientID=0;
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
                    string clientFullName = clientTableAdapter.GetNameByID(clientID) + " " + clientTableAdapter.GetSurnameByID(clientID);
                    this.scheduleTableAdapter.FillBySearch(this.dataSet1.Schedule, clientFullName);
                }
                else
                {
                    this.scheduleTableAdapter.Fill(this.dataSet1.Schedule);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        
           
            
        }


        

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int scheduleId = Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[0].Value);
                scheduleTableAdapter.UpdateStatusByID(scheduleId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void viewScheduleButton_Click(object sender, EventArgs e)
        {
            try
            {
                string scheduleDate = scheduleDataGridView.CurrentRow.Cells[1].Value.ToString();
                string startTime = scheduleDataGridView.CurrentRow.Cells[2].Value.ToString();
                string endTime = scheduleDataGridView.CurrentRow.Cells[3].Value.ToString();
                string province = scheduleDataGridView.CurrentRow.Cells[9].Value.ToString();
                string city = scheduleDataGridView.CurrentRow.Cells[10].Value.ToString();
                string streetName = scheduleDataGridView.CurrentRow.Cells[11].Value.ToString();
                string code = scheduleDataGridView.CurrentRow.Cells[12].Value.ToString();
                string beneficiary = beneficiaryTableAdapter.GetNameByID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[8].Value));
                string policyName = policyTypeTableAdapter.GetPolicyNameByPolicyID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[6].Value));
                string transport = transportTableAdapter.GetNameByID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[5].Value));
                string clientId = scheduleDataGridView.CurrentRow.Cells[7].Value.ToString();
                string firstName = clientTableAdapter.GetNameByID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[7].Value));
                string surname = clientTableAdapter.GetSurnameByID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[7].Value));
                string casket = casketTableAdapter.GetNameByID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[4].Value));
                string employee = employee_ScheduleTableAdapter.GetDriverNameByScheduleID(Convert.ToInt32(scheduleDataGridView.CurrentRow.Cells[0].Value));
                string displayScheduleDetails = $"ASEMUKELE FUNERAL SERVICE\n" +
                                                $"Schedule Date: {scheduleDate}\n" +
                                                $"Start Time: {startTime}\n" +
                                                $"End Time: {endTime}\n" +
                                                $"Client: {clientId} - {firstName} {surname}\n" +
                                                $"Employee: {employee}\n" +
                                                $"Casket: {casket}\n" +
                                                $"Transport: {transport}\n" +
                                                $"Policy Name: {policyName}\n" +
                                                $"Beneficiary: {beneficiary}\n" +
                                                $"Province: {province}\n" +
                                                $"City: {city}\n" +
                                                $"Street: {streetName}\n" +
                                                $"Postal Code: {code}";
                MessageBox.Show(displayScheduleDetails);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void refreshGrid()
        {
            try
            {
                this.scheduleTableAdapter.Fill(this.dataSet1.Schedule);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}