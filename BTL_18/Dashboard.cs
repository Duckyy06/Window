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
    public partial class Dashboard : Form
    {
        string connStr = @"Data Source=DESKTOP-S8AE05O\SQLEXPRESS;Initial Catalog=UserDB;Integrated Security=True;";
        public Dashboard(string name)
        {
            InitializeComponent();
            username.Text = "Xin chào " + name + " !";
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sqlgrid = "SELECT Time, Instructors, Student, Status FROM TableInf";
                    using (SqlDataAdapter da = new SqlDataAdapter(sqlgrid, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                    string sql = "SELECT COUNT(CASE WHEN Role = 'Học Viên' THEN 1 END) AS tonghv, COUNT (CASE WHEN Role = 'Giảng Viên' THEN 1 END) AS tonggv FROM LanguageCenter";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int totalstudents = reader["tonghv"] != DBNull.Value ? Convert.ToInt32(reader["tonghv"]) : 0;
                                int totallecturers = reader["tonggv"] != DBNull.Value ? Convert.ToInt32(reader["tonggv"]) : 0;
                                lbstudents.Text = "Học Viên: " + totalstudents;
                                lbclasses.Text = "Lớp Học: " + totallecturers*2;
                                lblecturers.Text = "Giảng Viên: " + totallecturers;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void username_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
