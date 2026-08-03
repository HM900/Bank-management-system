using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class Customer_infos : Form
    {
        public Customer_infos()
        {
            InitializeComponent();
        }
        public void FillIdAndName()
        {
            Connection.cn.Open();

            string query = "SELECT acc_number, name FROM customer";
            SqlCommand command = new SqlCommand(query, Connection.cn);

            SqlDataReader reader;
            reader = command.ExecuteReader();

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("acc_number", typeof(string));
            dataTable.Columns.Add("name", typeof(string));
            dataTable.Load(reader);

            // Assuming you have TextBox controls named txtStaffId and txtStaffName for manual entry
            cust_account_number.DataBindings.Clear();
            cust_account_number.DataBindings.Add("Text", dataTable, "acc_number");

            cust_name.DataBindings.Clear();
            cust_name.DataBindings.Add("Text", dataTable, "name");

            Connection.cn.Close();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            cust_account_number.Text = "";
            cust_ID.Text = "";
            cust_name.Text = "";
            cust_phone.Text = "";
            cust_add.Text = "";
            cust_gen.Text = "";
            cust_dob.Text = "";
            cust_identity.Text = "";
            cust_occ.Text = "";
            cust_balance.Text = "";
            cust_date.Text = "";
            dgv_customer_info.DataSource = null;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashBoard frm = new DashBoard();
            frm.Show();
        }

        private void cust_name_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cust_name.Text.Trim()))
            //{
            //    fetchdata();
            //}
        }

        private void cust_account_number_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cust_account_number.Text.Trim()))
            //{
            //    fetchdata();
            //}
        }


        private void button1_Click(object sender, EventArgs e)
        {

           string accountNumber = cust_account_number.Text.Trim();
           string name = cust_name.Text.Trim();

    Connection.cn.Open();
    fetchdata();

    DataTable dt = new DataTable();

    string query = "SELECT * FROM customer WHERE acc_number = @accountNumber OR name = @name";
    using (SqlCommand command = new SqlCommand(query, Connection.cn))
    {
        command.Parameters.AddWithValue("@accountNumber", accountNumber);
        command.Parameters.AddWithValue("@name", name);
        SqlDataAdapter da = new SqlDataAdapter(command);
        da.Fill(dt);
    }

    if (dt.Rows.Count > 0)
    {
        dgv_customer_info.DataSource = dt;
    }
    else
    {
        dgv_customer_info.DataSource = null;
        MessageBox.Show("No matching records found.");
    }

    Connection.cn.Close();
        }
        private void fillgraid()
        {
            string myquery = "select * from customer";
            SqlDataAdapter da = new SqlDataAdapter(myquery, Connection.cn);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            dgv_customer_info.DataSource = ds.Tables[0];
            dgv_customer_info.Refresh();
        }

        private void dgv_customer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            cust_account_number.Text = dgv_customer_info.CurrentRow.Cells[0].Value.ToString();
            cust_ID.Text = dgv_customer_info.CurrentRow.Cells[1].Value.ToString();
            cust_name.Text = dgv_customer_info.CurrentRow.Cells[2].Value.ToString();
            cust_phone.Text = dgv_customer_info.CurrentRow.Cells[3].Value.ToString();
            cust_add.Text = dgv_customer_info.CurrentRow.Cells[4].Value.ToString();
            cust_gen.Text = dgv_customer_info.CurrentRow.Cells[5].Value.ToString();
            cust_dob.Text = dgv_customer_info.CurrentRow.Cells[6].Value.ToString();
            
            cust_identity.Text = dgv_customer_info.CurrentRow.Cells[6].Value.ToString();
            cust_occ.Text = dgv_customer_info.CurrentRow.Cells[7].Value.ToString();
            cust_balance.Text = dgv_customer_info.CurrentRow.Cells[8].Value.ToString();
            cust_date.Text = dgv_customer_info.CurrentRow.Cells[9].Value.ToString();
            cust_balance.Text = dgv_customer_info.CurrentRow.Cells[10].Value.ToString();

        }
        string ID, name, phone, address_, gender, dob, iden, occ, acc_number, Datee, balance;
        public void fetchdata()
        {
            string query = "select * from customer where acc_number = @searchValue OR name = @searchValues";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            c.Parameters.AddWithValue("@searchValue", cust_account_number.Text.Trim());
            c.Parameters.AddWithValue("@searchValues", cust_name.Text.Trim());

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(c);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                ID = dr["ID"].ToString();
                name = dr["name"].ToString();
                phone = dr["phone"].ToString();
                address_ = dr["address_"].ToString();
                gender = dr["gender"].ToString();
                dob = dr["dob"].ToString();
                iden = dr["iden"].ToString();
                occ = dr["occ"].ToString();
                acc_number = dr["acc_number"].ToString();
                Datee = dr["Datee"].ToString();
                balance = dr["balance"].ToString();

                cust_ID.Text = ID;
                cust_name.Text = name;
                cust_phone.Text = phone;
                cust_add.Text = address_;
                cust_gen.Text = gender;
                cust_dob.Text = dob;
                cust_identity.Text = iden;
                cust_occ.Text = occ;
                cust_account_number.Text = acc_number;
                cust_date.Text = Datee;
                cust_balance.Text = balance;
            }
            else
            {
                // Handle the case when no matching records are found
                MessageBox.Show("No matching records found.");
            }
        }

        private bool isrecordexist(string str)
        {
            bool b;
            Connection.cn.Open();
            String sql = "Select * from customer where ID ='" + str + "'";
            SqlCommand cmd = new SqlCommand(sql, Connection.cn);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read() == true)
            {
                b = true;
            }

            else
            {
                b = false;
            }
            Connection.cn.Close();
            return b;
        }


        private void Customer_infos_Load(object sender, EventArgs e)
        {
            //FillIdAndName();
            //fillgraid();
        }
    }
}
