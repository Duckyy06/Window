using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_18
{
    public partial class SignUp : Form
    {
        string connStr =
"Data Source=DESKTOP-S8AE05O\\SQLEXPRESS;"+
"Initial Catalog=UserDB;"+
"Integrated Security=True;"+
"TrustServerCertificate=True";
        public SignUp()
        {
            InitializeComponent();
            warning.Text = "";
            btnsignup.Enabled = false;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tbxUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql =
                    @"INSERT INTO LanguageCenter
                    (UserName, PassWord,Role)
                    VALUES
                    (@user,@pass,@role)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", tbxUserName.Text);
                    cmd.Parameters.AddWithValue("@pass", tbxPassWord.Text);
                    cmd.Parameters.AddWithValue("@role", cbRole.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Đăng ký thành công !");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            this.Hide();
            LogIn lg = new LogIn();
            lg.Show();
        }

        private void tbxconfirmPassWord_TextChanged(object sender, EventArgs e)
        {
            checkpassword();
        }
        private void checkpassword()
        {
            string pass = tbxPassWord.Text;
            string cfpass = tbxconfirmPassWord.Text;
            if (cfpass == "")
            {
                warning.Text = "";
                btnsignup.Enabled = false;
                return;
            }
            if (pass != cfpass)
            {
                warning.ForeColor = Color.Red;
                warning.Text = "Mật khẩu không trùng khớp !";
                btnsignup.Enabled = false;
            }
            else
            {
                warning.ForeColor = Color.Green;
                warning.Text = "Mật khẩu trùng khớp !";
                btnsignup.Enabled = true;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
