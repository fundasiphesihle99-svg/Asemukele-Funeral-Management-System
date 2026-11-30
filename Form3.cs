using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Asemukele_Management_and_Scheduling_System.DataSet1TableAdapters;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Asemukele_Management_and_Scheduling_System
{
    public partial class Form3 : Form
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
        public Form3()
        {
            InitializeComponent();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                this.employeeTableAdapter.Fill(this.dataSet1.Employee);
                this.WindowState = FormWindowState.Maximized;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void employeeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.employeeBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.dataSet1);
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
                string firstName = textBox1.Text.Trim();
                string surname = textBox2.Text.Trim();
                string SAID_Number = textBox7.Text.Trim();
                string phoneNumber = textBox3.Text.Trim();
                string email = textBox4.Text.Trim();
                string jobTitle = comboBox1.SelectedItem?.ToString() ?? string.Empty;
                string province = comboBox2.SelectedItem?.ToString() ?? string.Empty;
                string city = textBox9.Text.Trim();
                string street = textBox10.Text.Trim();
                string postal_code = textBox11.Text.Trim();
                string userName = textBox5.Text.Trim();
                string password = textBox8.Text.Trim();




                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(surname) || string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(jobTitle) || string.IsNullOrEmpty(province) || string.IsNullOrEmpty(city) || string.IsNullOrEmpty(street) || string.IsNullOrEmpty(postal_code) || string.IsNullOrEmpty(SAID_Number))
                {
                    MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(firstName) || firstName.Length < 2)
                {
                    MessageBox.Show("Please enter a valid Name.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    textBox1.Clear();
                    return;
                }

                foreach (char c in firstName)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        MessageBox.Show("Name must contain only letters.", "Input Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        textBox1.Clear();
                        return;
                    }
                }
                if (string.IsNullOrEmpty(surname) || surname.Length < 2)
                {
                    MessageBox.Show("Please enter a valid Surname.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    textBox1.Clear();
                    return;
                }

                foreach (char c in surname)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        MessageBox.Show("A Surname must contain only letters.", "Input Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        textBox1.Clear();
                        return;
                    }
                }


                if (!long.TryParse(phoneNumber, out _))
                {
                    MessageBox.Show("Please enter a valid phone number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox3.Clear();
                    return;
                }
                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox4.Clear();
                    return;
                }
                if (SAID_Number.Length != 13 || !SAID_Number.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter a valid 13-digit RSA ID number.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    textBox7.Clear();
                    return;
                }
                if (string.IsNullOrEmpty(city) || city.Length < 2)
                {
                    MessageBox.Show("Please enter a valid city name.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    textBox9.Clear();
                    return;
                }

                foreach (char c in city)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        MessageBox.Show("City name must contain only letters.", "Input Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        textBox9.Clear();
                        return;
                    }
                }

                if (street.Length < 3)
                {
                    MessageBox.Show("Please enter a valid street name.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    textBox10.Clear();
                    return;
                }

                foreach (char c in street)
                {
                    if (!char.IsLetterOrDigit(c) && c != ' ')
                    {
                        MessageBox.Show("Street name must contain letters , numbers or spaces", "Input Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        textBox10.Clear();
                        return;
                    }
                }

                if (postal_code.Length != 4 || !postal_code.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter a valid 4-digit postal code.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    textBox11.Clear();
                    return;
                }
                if (comboBox1.SelectedIndex == 2 || comboBox1.SelectedIndex == 1)
                {
                    if (userName != null && password != null)
                    {
                        if (userName.Length < 5 || password.Length < 5)
                        {
                            MessageBox.Show("Username and password must be at least 5 characters long.", "Input Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox5.Clear();
                            textBox8.Clear();
                            return;
                        }
                        else
                        {

                            loginTableAdapter1.InsertLoginCredentials(userName, password);
                            textBox5.Clear();
                            textBox8.Clear();
                        }

                    }

                }

                employeeTableAdapter.NewEmployee(firstName, surname, phoneNumber, email, jobTitle, SAID_Number, city, postal_code, province, "Active", street);
                employeeTableAdapter.Fill(this.dataSet1.Employee);
                MessageBox.Show("Employee Added");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
                textBox7.Clear();
                textBox9.Clear();
                textBox10.Clear();
                textBox11.Clear();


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
                employeeTableAdapter.changeStatus(Convert.ToInt32(employeeDataGridView.CurrentRow.Cells[0].Value.ToString()));
                MessageBox.Show("Employee Status Changed");
                employeeTableAdapter.Fill(this.dataSet1.Employee);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox6.Text))
                {
                    employeeTableAdapter.Fill(this.dataSet1.Employee);
                }
                else
                {
                    if (textBox6.Text.All(char.IsDigit))
                    {
                        employeeTableAdapter.FillById(this.dataSet1.Employee, Convert.ToInt32(textBox6.Text));
                    }
                    else
                    {
                        employeeTableAdapter.FillByNameSurnameEmail(this.dataSet1.Employee, textBox6.Text, textBox6.Text, textBox6.Text);
                    }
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

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

            try
            {
                employeeBindingSource.EndEdit();
                employeeTableAdapter.Update(dataSet1.Employee);
                MessageBox.Show("Updated Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void employeeDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Fill all required spaces");
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == 2 || comboBox1.SelectedIndex == 1)
                {
                    textBox5.ReadOnly = false;
                    textBox8.ReadOnly = false;
                }
                else 
                {
                    textBox5.ReadOnly = true;
                    textBox8.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
