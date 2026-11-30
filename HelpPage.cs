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
    public partial class HelpPage : Form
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
        public HelpPage()
        {
            InitializeComponent();
        }

        private void HelpPage_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
