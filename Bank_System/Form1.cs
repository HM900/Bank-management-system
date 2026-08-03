using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class Loginform : Form
    {
        public Loginform()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            if ( password_txt.Text == "" || role_txt.SelectedItem == null)
            {
                MessageBox.Show("Not allowed to be empty");
            }
            else
            {
                Connection.cn.Open();
                string sql = "SELECT roleemployee, userpassword FROM Logins";
                SqlCommand cm = new SqlCommand(sql, Connection.cn);
                SqlDataReader dr = cm.ExecuteReader();

                while (dr.Read() == true) 
                {
                    if (dr[0].ToString() == role_txt.SelectedItem.ToString() && dr[1].ToString() == password_txt.Text)
                    {
                        Connection.usertype = role_txt.SelectedItem.ToString();
                        this.Hide();
                        Branches frm = new Branches();
                        frm.Show();
                        Connection.cn.Close();
                        return;
                    }
                }

                MessageBox.Show("Invalid username or passwoerd");
                Connection.cn.Close();
                dr.Close();


            }
        }

        private void role_txt_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle the selected index change event for the role_txt ComboBox
            // You can put your code here if you need to perform actions when the selection changes
        }
    }
}

       


