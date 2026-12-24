using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShCityFood
{
    public partial class AuthorizationForm : Form
    {
        public AuthorizationForm()
        {
            InitializeComponent();
            lblWarn.Visible = false;
            this.AcceptButton = btnCon;

			UITheme.ApplyToForm(this);
			this.Text = "Городская еда — Вход";

			rtbId.KeyDown += (s, e) =>
			{
				if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
				{
					e.SuppressKeyPress = true;
					rtbPass.Focus();
				}
			};

			rtbPass.KeyDown += (s, e) =>
			{
				if (e.KeyCode == Keys.Up)
				{
					e.SuppressKeyPress = true;
					rtbId.Focus();
				}
				else if (e.KeyCode == Keys.Enter)
				{
					e.SuppressKeyPress = true;
					btnCon.PerformClick();
				}
			};

		}

		private void btnCon_Click(object sender, EventArgs e)
        {
            string idText = rtbId.Text.Trim();
            string passText = rtbPass.Text.Trim();

            if (int.TryParse(idText, out int id) && MainController.Auth(id, passText))
            {
                lblWarn.Visible = false;

                MainForm main = new MainForm();
                main.FormClosed += (s, args) => Application.Exit();
                main.Show();

                this.Hide();
            }
            else
            {
                lblWarn.Text = "Ошибка: неверный логин (id) или пароль!";
                lblWarn.ForeColor = Color.Red;
                lblWarn.Visible = true;
            }
        }

    }
}