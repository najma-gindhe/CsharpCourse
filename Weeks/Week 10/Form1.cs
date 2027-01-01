using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ADOPractice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connection);

            string query = "select * from Students";

            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            DataSet ds = new DataSet();

            da.Fill(ds);

            dataGridView1.DataSource = ds.Tables[0];


        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connection);

            string query = "insert into students values(@stid,@fullname,@mobile");

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@stid", txtId.Text);
            cmd.Parameters.AddWithValue("@Fullname", txtfullname.Text);
            cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text);

            cmd.ExecuteNonQuery();
            MailSettingsSectionG

                conn.close




        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.Open();

            string query = "update students set fullname= @fullname, mobile=@mobile where stid=@stid";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text);
            cmd.Parameters.AddWithValue("@mobile", txtMobile.Text);
            cmd.Parameters.AddWithValue("@fullname", txtId.Text);

            int rows = cmd.ExecuteNonQuery();
            if (rows > 0) {
                MessageBox.Show("Record Update");

            else {
                    MessageBox.Show("Record not found");

                }

             con.Close();



            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();


        con.Open();
        }
    }
}
