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
    public partial class Claims : Form
    {
        public Claims()
        {
            InitializeComponent();
        }

        private void claimBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.claimBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dataSet1);

        }

        private void Claims_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.Claim' table. You can move, or remove it, as needed.
            this.claimTableAdapter.Fill(this.dataSet1.Claim);
            //claimBindingSource.DataSource = dataSet1;
            //claimBindingSource.DataMember = "Claim";
            //claimBindingSource.DataSource = claimBindingSource;

            claimBindingSource.CurrentChanged += claimBindingSource_CurrentChanged;
            SetButtons();
        }
        private void claimBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            SetButtons();
        }
        private DataSet1.ClaimRow CurrentClaim()
        {
            return (claimBindingSource.Current as DataRowView)?.Row as DataSet1.ClaimRow;
        }
        private void SetButtons()
        {
            var claim = (claimBindingSource.Current as DataRowView)?.Row as DataSet1.ClaimRow;
            bool canRespond = claim != null && !claim.ResponseSeen;
            approveButton.Enabled = rejectButton.Enabled = rejectRTB.Enabled = canRespond;
            rejectRTB.Text = (claim == null || claim.IsResponseMessageNull()) ? "" : claim.ResponseMessage;
        }

        private void rejectButton_Click(object sender, EventArgs e)
        {
            var claim = CurrentClaim();
            if (claim == null) return;

            if (string.IsNullOrWhiteSpace(rejectRTB.Text))
            {
                MessageBox.Show("Please write the reason for rejection.");
                return;
            }
            claimTableAdapter.RejectClaim(rejectRTB.Text.Trim(), claim.ClaimID);
            claimTableAdapter.Fill(dataSet1.Claim);
        }

        private void approveButton_Click(object sender, EventArgs e)
        {
            var claim = CurrentClaim();
            if (claim == null) return;

            var schedule = new AddSchedule(claim.ClaimID) { Dock = DockStyle.Fill };

            using (var host = new Form())
            {
                host.Text = "Approve Claim - Add Schedule";
                host.StartPosition = FormStartPosition.CenterParent;
                host.FormBorderStyle = FormBorderStyle.FixedDialog;
                host.MaximizeBox = false;
                host.MinimizeBox = false;
                host.ClientSize = schedule.Size;
                host.Controls.Add(schedule);

                schedule.ScheduleSaved += (s, args) => host.DialogResult = DialogResult.OK;

                if (host.ShowDialog(this) == DialogResult.OK)
                    claimTableAdapter.Fill(dataSet1.Claim);
            }
        }
    }
}
