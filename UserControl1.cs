using Asemukele_Management_and_Scheduling_System.Properties;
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
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Program.UserRole)) return;

            if (Program.UserRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
            {
                button2.Enabled = false; // DASHBOARD
                button7.Enabled = false; // EMPLOYEE MANAGEMENT
                button6.Enabled = false; // POLICY OPTIONS
                // Label clicks
                label7.Enabled = false; // DASHBOARD
                label4.Enabled = false; // EMPLOYEE MANAGEMENT
                label5.Enabled = false; // POLICY OPTIONS

            }
            else if (Program.UserRole.Equals("Manager", StringComparison.OrdinalIgnoreCase))
            {
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                button7.Enabled = true;
                button6.Enabled = true;
                Client.Enabled = true;
                // Label clicks

            }
            else
            {
                MessageBox.Show("Unrecognized Role. Please contact the Manager.", "Role verification", MessageBoxButtons.OK);
            }

            }

        private void label3_Click_1(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form2 f2 = new Form2();
            f2.Show();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form3 f3 = new Form3();
            f3.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void Client_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form2 f2 =  new Form2();
            f2.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form3 f3 = new Form3();
            f3.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            PolicyOptions f4 = new PolicyOptions();
            f4.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form5 f5 = new Form5();
            f5.Show();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Payment f7 = new Payment();
            f7.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form6 f6 = new Form6();
            f6.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            PolicyOptions f4 = new PolicyOptions();
            f4.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form5 f5 = new Form5();
            f5.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Payment f7 = new Payment();
            f7.Show();
        }

        private void label7_Click_1(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form6 f6 = new Form6();
            f6.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            HelpPage f7 = new HelpPage();
            f7.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            HelpPage f7 = new HelpPage();
            f7.Show();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Form currentForm = this.FindForm();
            currentForm.Close();
            Claims f7 = new Claims();
            f7.Show();
        }
    }
}
