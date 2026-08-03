using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class BusinessAccount : Form
    {
        string sql;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataSet ds;
        public BusinessAccount()
        {
            InitializeComponent();
        }
        private void fillgraid()
        {
            sql = "select * from bus_acc";
            da = new SqlDataAdapter(sql, Connection.cn);
            ds = new DataSet(); // Instantiate a new instance of DataSet
            da.Fill(ds, "bus_acc");
            dgv_bus_acc.DataSource = ds.Tables["bus_acc"];
            dgv_bus_acc.Refresh();
        }


        private void BusinessAccount_Load(object sender, EventArgs e)
        {
            fillgraid();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashBoard frm = new DashBoard();
            frm.Show();
        }

        private void dgv_bus_acc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            cust_ID.Text = dgv_bus_acc.CurrentRow.Cells[0].Value.ToString();
            cus_name.Text = dgv_bus_acc.CurrentRow.Cells[1].Value.ToString();
            company_name.Text = dgv_bus_acc.CurrentRow.Cells[2].Value.ToString();
            acc_no.Text = dgv_bus_acc.CurrentRow.Cells[3].Value.ToString();

            cus_phone.Text = dgv_bus_acc.CurrentRow.Cells[4].Value.ToString();
            cust_address.Text = dgv_bus_acc.CurrentRow.Cells[5].Value.ToString();
           
            cus_idintity.Text = dgv_bus_acc.CurrentRow.Cells[6].Value.ToString();
            balance.Text = dgv_bus_acc.CurrentRow.Cells[7].Value.ToString();
            income.Text = dgv_bus_acc.CurrentRow.Cells[8].Value.ToString();
            cust_date.Text = dgv_bus_acc.CurrentRow.Cells[9].Value.ToString();
            DateTime datee;
            if (DateTime.TryParseExact(dgv_bus_acc.CurrentRow.Cells[9].Value.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out datee))
            {
                cust_date.Value = datee;
            }
            else
            {
                // Handle invalid date format
                // For example, show an error message or set a default date
                cust_date.Value = DateTime.Now; // Set a default value or NULL if needed
            }

        }
        private bool isrecordexist(string str)
        {
            bool b;
            Connection.cn.Open();
            sql = "Select * from bus_acc where ID='" + str + "'";
            cmd = new SqlCommand(sql, Connection.cn);
            dr = cmd.ExecuteReader();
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

        private int customerCounter = 1;

        private string GeneratebusinesstID() { 
            Connection.cn.Open();

            string query = "SELECT MAX(ID) FROM bus_acc";
            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int highestID = Convert.ToInt32(result);
                    customerCounter = highestID + 1; // Set the counter to the next available ID
                }
                Connection.cn.Close();
            }
            string customerID = customerCounter.ToString();
            customerCounter++; // Increment the counter for the next payment
            return customerID;

        }

        private int accountnoCounter = 7000;

        private string GenerateAccountNumber()
        {

            Connection.cn.Open();

            string query = "SELECT COALESCE(MAX(acc_number), 0) FROM bus_acc";

            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int highestAccountNumber = Convert.ToInt32(result);

                    if (highestAccountNumber < 7000)
                    {
                        accountnoCounter = 7000;
                    }
                    else
                    {
                        accountnoCounter = highestAccountNumber + 1;
                    }
                }
                Connection.cn.Close();
            }


            string accountNumber = accountnoCounter.ToString();
            accountnoCounter++; 
            return accountNumber;
        }
        private void Insert()
        {
            string customerID = GeneratebusinesstID();
            cust_ID.Text = customerID;
            string accountnumber = GenerateAccountNumber();
            acc_no.Text = accountnumber;

            Connection.cn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.Connection = Connection.cn;

            cmd.CommandText = @"INSERT INTO bus_acc (ID, name, comp_name,acc_number, phone,address_,iden,balance, income,Datee)
                    VALUES (@ID,@name, @comp_name,@acc_number, @phone, @address_, @iden,@balance, @income,@Datee)";

            cmd.Parameters.AddWithValue("@ID", cust_ID.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@name", cus_name.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@comp_name", company_name.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@acc_number", acc_no.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@phone", cus_phone.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@address_", cust_address.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@iden", cus_idintity.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@balance", balance.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@income", income.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@Datee", DateTime.Parse(cust_date.Text.ToString().Trim()));


            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Saved Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);


            }

            Connection.cn.Close();
            fillgraid();
        }

        private void update()
        {
            DialogResult rs;
            rs = MessageBox.Show("Are You Sure You want To update it!", "HMS", MessageBoxButtons.YesNo);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    Connection.cn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = Connection.cn;

                    cmd.CommandText = "UPDATE bus_acc SET name = @name, comp_name = @comp_name, acc_number = @acc_number, phone = @phone,address_ = @address_, iden = @iden, balance = @balance,income= @income, Datee = @Datee WHERE ID = @ID";

                    cmd.Parameters.AddWithValue("@ID", cust_ID.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@name", cus_name.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@comp_name", company_name.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@acc_number", acc_no.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@phone", cus_phone.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@address_", cust_address.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@iden", cus_idintity.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@balance", balance.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@income", income.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@Datee", DateTime.Parse(cust_date.Text.ToString().Trim()));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Updated Successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    Connection.cn.Close();
                    fillgraid();
                }
            }
        }

        private void delete()
        {


            DialogResult rs;
            rs = MessageBox.Show("Are You Sure You want To delete it!", "HMS", MessageBoxButtons.YesNo);
            if (rs == DialogResult.Yes)
            {
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.Text;
                cmd.Connection = Connection.cn;

                cmd.CommandText = "DELETE FROM bus_acc WHERE ID = @ID";
                cmd.Parameters.AddWithValue("@ID", cust_ID.Text.ToString().Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted Successfully");

                Connection.cn.Close();
                fillgraid();
            }
        }




        private void button5_Click(object sender, EventArgs e)
        {
            cust_ID.Text = "";
            cus_name.Text = "";
            company_name.Text = "";
            acc_no.Text = "";
            cus_phone.Text = "";
            cust_address.Text = "";
            cus_idintity.Text = "";
            balance.Text = "";
            income.Text = "";
            cust_date.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            delete();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            update();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Insert();
        }
    }
}
