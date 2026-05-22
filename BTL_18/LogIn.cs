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
using System.Xml.Linq;

namespace BTL_18
{
    public partial class LogIn : Form
    {
        string connStr =
@"Data Source=DESKTOP-S8AE05O\SQLEXPRESS;
Initial Catalog=UserDB;
Integrated Security=True;
TrustServerCertificate=True";
        public LogIn()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT UserName FROM LanguageCenter
                    WHERE UserName=@user AND PassWord=@pass";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", tbxUserName.Text);
                    cmd.Parameters.AddWithValue("@pass", tbxPassWord.Text);
                    SqlDataReader rd = cmd.ExecuteReader();
                    if (rd.Read())
                    {
                        MessageBox.Show("Đăng nhập thành công !");
                        Dashboard db = new Dashboard(rd["UserName"].ToString());
                        this.Hide();
                        db.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu !","Lỗi");
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void tbxUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát chương trình?", "Thông báo",MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            SignUp sg = new SignUp();
            this.Hide();
            sg.ShowDialog();
            this.Show();
        }

        //private void button1_Click_1(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        SqlConnection conn =
        //            new SqlConnection(connStr);

        //        conn.Open();

        //        MessageBox.Show("Kết nối thành công");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}
    }
}
