using System;
using System.Drawing;
using System.Windows.Forms;

namespace MDI_POS
{
    public class POSCashierForm : Form
    {
        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblPrice;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnClear;

        public POSCashierForm()
        {
            this.Text = "POS Cashier";
            this.Size = new Size(500, 380);
            this.StartPosition = FormStartPosition.Manual;

            lblTitle = new Label();
            lblTitle.Text = "POS Cashier";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.Location = new Point(170, 15);
            lblTitle.AutoSize = true;

            lblName = new Label();
            lblName.Text = "Item Name:";
            lblName.Location = new Point(30, 70);
            lblName.AutoSize = true;

            txtName = new TextBox();
            txtName.Location = new Point(130, 67);
            txtName.Width = 200;

            lblPrice = new Label();
            lblPrice.Text = "Price:";
            lblPrice.Location = new Point(30, 110);
            lblPrice.AutoSize = true;

            txtPrice = new TextBox();
            txtPrice.Location = new Point(130, 107);
            txtPrice.Width = 200;

            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(130, 160);
            btnAdd.Width = 90;

            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Location = new Point(240, 160);
            btnClear.Width = 90;
            btnClear.Click += new EventHandler(btnClear_Click);

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtPrice);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnClear);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPrice.Clear();
        }
    }

    public class POSAdministratorForm : Form
    {
        private Label lblTitle;
        private Label lblUser;
        private TextBox txtUser;
        private Label lblPass;
        private TextBox txtPass;
        private Button btnLogin;

        public POSAdministratorForm()
        {
            this.Text = "POS Administrator";
            this.Size = new Size(500, 380);
            this.StartPosition = FormStartPosition.Manual;

            lblTitle = new Label();
            lblTitle.Text = "POS Administrator";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.Location = new Point(150, 15);
            lblTitle.AutoSize = true;

            lblUser = new Label();
            lblUser.Text = "Username:";
            lblUser.Location = new Point(30, 70);
            lblUser.AutoSize = true;

            txtUser = new TextBox();
            txtUser.Location = new Point(130, 67);
            txtUser.Width = 200;

            lblPass = new Label();
            lblPass.Text = "Password:";
            lblPass.Location = new Point(30, 110);
            lblPass.AutoSize = true;

            txtPass = new TextBox();
            txtPass.Location = new Point(130, 107);
            txtPass.Width = 200;
            txtPass.PasswordChar = '*';

            btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.Location = new Point(130, 155);
            btnLogin.Width = 90;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
        }
    }

    public class UserAccountForm : Form
    {
        private Label lblTitle;
        private Label lblAccount;
        private TextBox txtAccount;
        private Button btnSave;

        public UserAccountForm()
        {
            this.Text = "User Account";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.Manual;

            lblTitle = new Label();
            lblTitle.Text = "User Account";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.Location = new Point(155, 15);
            lblTitle.AutoSize = true;

            lblAccount = new Label();
            lblAccount.Text = "Account Name:";
            lblAccount.Location = new Point(30, 70);
            lblAccount.AutoSize = true;

            txtAccount = new TextBox();
            txtAccount.Location = new Point(140, 67);
            txtAccount.Width = 200;

            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(140, 115);
            btnSave.Width = 90;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblAccount);
            this.Controls.Add(txtAccount);
            this.Controls.Add(btnSave);
        }
    }

    public class PayrollForm : Form
    {
        private Label lblTitle;
        private Label lblEmpId;
        private TextBox txtEmpId;
        private Label lblSalary;
        private TextBox txtSalary;
        private Button btnCompute;

        public PayrollForm()
        {
            this.Text = "Payroll";
            this.Size = new Size(450, 320);
            this.StartPosition = FormStartPosition.Manual;

            lblTitle = new Label();
            lblTitle.Text = "Payroll";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.Location = new Point(185, 15);
            lblTitle.AutoSize = true;

            lblEmpId = new Label();
            lblEmpId.Text = "Employee ID:";
            lblEmpId.Location = new Point(30, 70);
            lblEmpId.AutoSize = true;

            txtEmpId = new TextBox();
            txtEmpId.Location = new Point(140, 67);
            txtEmpId.Width = 180;

            lblSalary = new Label();
            lblSalary.Text = "Basic Salary:";
            lblSalary.Location = new Point(30, 110);
            lblSalary.AutoSize = true;

            txtSalary = new TextBox();
            txtSalary.Location = new Point(140, 107);
            txtSalary.Width = 180;

            btnCompute = new Button();
            btnCompute.Text = "Compute";
            btnCompute.Location = new Point(140, 155);
            btnCompute.Width = 90;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblEmpId);
            this.Controls.Add(txtEmpId);
            this.Controls.Add(lblSalary);
            this.Controls.Add(txtSalary);
            this.Controls.Add(btnCompute);
        }
    }

    public class EmployeeInformationForm : Form
    {
        private Label lblTitle;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblPosition;
        private TextBox txtPosition;
        private Button btnSave;
        private Button btnCancel;

        public EmployeeInformationForm()
        {
            this.Text = "Employee Information";
            this.Size = new Size(480, 360);
            this.StartPosition = FormStartPosition.Manual;

            lblTitle = new Label();
            lblTitle.Text = "Employee Information";
            lblTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTitle.Location = new Point(130, 15);
            lblTitle.AutoSize = true;

            lblFirstName = new Label();
            lblFirstName.Text = "First Name:";
            lblFirstName.Location = new Point(30, 70);
            lblFirstName.AutoSize = true;

            txtFirstName = new TextBox();
            txtFirstName.Location = new Point(140, 67);
            txtFirstName.Width = 200;

            lblLastName = new Label();
            lblLastName.Text = "Last Name:";
            lblLastName.Location = new Point(30, 110);
            lblLastName.AutoSize = true;

            txtLastName = new TextBox();
            txtLastName.Location = new Point(140, 107);
            txtLastName.Width = 200;

            lblPosition = new Label();
            lblPosition.Text = "Position:";
            lblPosition.Location = new Point(30, 150);
            lblPosition.AutoSize = true;

            txtPosition = new TextBox();
            txtPosition.Location = new Point(140, 147);
            txtPosition.Width = 200;

            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(140, 200);
            btnSave.Width = 90;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(250, 200);
            btnCancel.Width = 90;
            btnCancel.Click += new EventHandler(btnCancel_Click);

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblFirstName);
            this.Controls.Add(txtFirstName);
            this.Controls.Add(lblLastName);
            this.Controls.Add(txtLastName);
            this.Controls.Add(lblPosition);
            this.Controls.Add(txtPosition);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}