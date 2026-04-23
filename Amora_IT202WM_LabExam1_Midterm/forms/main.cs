using System;
using System.Windows.Forms;

namespace MDI_POS
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void posCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashierForm newMDIChild = new POSCashierForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashierForm newMDIChild = new POSCashierForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void posAdministratorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSAdministratorForm newMDIChild = new POSAdministratorForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void userAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserAccountForm newMDIChild = new UserAccountForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void payrollToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollForm newMDIChild = new PayrollForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void employeeInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeInformationForm newMDIChild = new EmployeeInformationForm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorContextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerContextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void cascadeContextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
