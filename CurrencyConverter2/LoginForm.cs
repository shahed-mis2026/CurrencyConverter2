using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Text = "Currency Converter Application";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(500, 300);
            AcceptButton = btnLogin;

            txtUser.SetBounds(100, 90, 200, 25);
            txtPass.SetBounds(100, 140, 200, 25);
            btnLogin.SetBounds(100, 195, 200, 35);
            btnLogin.BackColor = Color.FromArgb(36, 106, 160);
            btnLogin.ForeColor = Color.White;

            Controls.Add(new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Tahoma", 16),
                Bounds = new Rectangle(100, 30, 300, 40)
            });
            Controls.Add(new Label { Text = "اسم المستخدم", Bounds = new Rectangle(310, 93, 110, 25) });
            Controls.Add(new Label { Text = "كلمة المرور", Bounds = new Rectangle(310, 143, 110, 25) });
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "Admin" && txtPass.Text == "123")
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور خطأ");
                txtPass.Clear();
                txtPass.Focus();
            }
        }
    }
}