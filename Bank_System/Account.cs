using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class Account : Form
    {
        string sql;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataSet ds;
        public Account()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashBoard frm = new DashBoard();
            frm.Show();
        }

        private void Account_Load(object sender, EventArgs e)
        {
            fillgraid();
        }
        private void fillgraid()
        {
            sql = "select * from customer";
            da = new SqlDataAdapter(sql, Connection.cn);
            ds = new DataSet(); // Instantiate a new instance of DataSet
            da.Fill(ds, "customer");
            dgv_customer.DataSource = ds.Tables["customer"];
            dgv_customer.Refresh();
        }

        private void dgv_customer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            cust_ID.Text = dgv_customer.CurrentRow.Cells[0].Value.ToString();
            cus_name.Text = dgv_customer.CurrentRow.Cells[1].Value.ToString();
            cus_phone.Text = dgv_customer.CurrentRow.Cells[2].Value.ToString();
            cust_address.Text = dgv_customer.CurrentRow.Cells[3].Value.ToString();
            cus_gender.Text = dgv_customer.CurrentRow.Cells[4].Value.ToString();
            DateTime dob;
            if (DateTime.TryParseExact(dgv_customer.CurrentRow.Cells[5].Value.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
            {
                dob_cus.Value = dob;
            }
            else
            {
                // Handle invalid date format
                // For example, show an error message or set a default date
                dob_cus.Value = DateTime.Now; // Set a default value or NULL if needed
            }
            cus_idintity.Text = dgv_customer.CurrentRow.Cells[6].Value.ToString();
            cus_occ.Text = dgv_customer.CurrentRow.Cells[7].Value.ToString();
            cust_acc_no.Text = dgv_customer.CurrentRow.Cells[8].Value.ToString();
            DateTime datee;
            if (DateTime.TryParseExact(dgv_customer.CurrentRow.Cells[9].Value.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out datee))
            {
                cust_date.Value = datee;
            }
            else
            {
                // Handle invalid date format
                // For example, show an error message or set a default date
                cust_date.Value = DateTime.Now; // Set a default value or NULL if needed
            }
            cus_balance.Text = dgv_customer.CurrentRow.Cells[10].Value.ToString();

        }
        private bool isrecordexist(string str)
        {
            bool b;
            Connection.cn.Open();
            sql = "Select * from student where Student_ID='" + str + "'";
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

        private string GeneratecustomertID()
        {
            Connection.cn.Open();

            string query = "SELECT MAX(ID) FROM customer";
            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int highestcustomerID = Convert.ToInt32(result);
                    customerCounter = highestcustomerID + 1; // Set the counter to the next available ID
                }
                Connection.cn.Close();
            }
            string customerID = customerCounter.ToString();
            customerCounter++; // Increment the counter for the next payment
            return customerID;

        }


        private int accountnoCounter = 9999;

        private string GenerateAccountNumber()
        {
            
                Connection.cn.Open();

                string query = "SELECT ISNULL(MAX(acc_number), 0) FROM customer";
                using (SqlCommand command = new SqlCommand(query, Connection.cn))
                {
                    object result = command.ExecuteScalar();

                    if (result != DBNull.Value)
                    {
                        int highestAccountNumber = Convert.ToInt32(result);

                        if (highestAccountNumber < 9999)
                        {
                            accountnoCounter = 9999;
                        }
                        else
                        {
                            accountnoCounter = highestAccountNumber + 1;
                        }
                    }
                Connection.cn.Close();
            }
            

            string accountNumber = accountnoCounter.ToString();
            accountnoCounter++; // Increment the counter for the next account number
            return accountNumber;
        }




        private void Insert()
        {
            string customerID = GeneratecustomertID();
            cust_ID.Text = customerID;

            string accountno = GenerateAccountNumber();
            cust_acc_no.Text = accountno;
            Connection.cn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.Connection = Connection.cn;

            cmd.CommandText = @"INSERT INTO customer (ID, name, phone, address_,gender,dob,iden,occ, acc_number,Datee,balance)
                    VALUES (@ID, @name, @phone, @address_,@gender, @dob, @iden, @occ,@acc_number, @Datee,@balance)";

            cmd.Parameters.AddWithValue("@ID", cust_ID.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@name", cus_name.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@phone", cus_phone.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@address_", cust_address.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@gender", cus_gender.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@dob", DateTime.Parse(dob_cus.Text.ToString().Trim()));
            cmd.Parameters.AddWithValue("@iden", cus_idintity.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@occ", cus_occ.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@acc_number", cust_acc_no.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@Datee", DateTime.Parse(cust_date.Text.ToString().Trim()));
            cmd.Parameters.AddWithValue("@balance", cus_balance.Text.ToString().Trim());

            DateTime dob = dob_cus.Value;
            DateTime currentDate = DateTime.Now;
            int age = currentDate.Year - dob.Year;

            // Check if the birthday has occurred this year
            if (dob.Date > currentDate.AddYears(-age))
            {
                age--;
            }

            if (age < 18)
            {
                MessageBox.Show("Customer must be 18 years or older.");
                Connection.cn.Close();
                return;
            }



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

                    cmd.CommandText = "UPDATE customer SET name = @name, phone = @phone, address_ = @address_, gender = @gender,dob = @dob, iden = @iden, occ = @occ,acc_number= @acc_number, Datee = @Datee, balance = @balance WHERE ID = @ID";

                    cmd.Parameters.AddWithValue("@ID", cust_ID.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@name", cus_name.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@phone", cus_phone.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@address_", cust_address.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@gender", cus_gender.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@dob", dob_cus.Value); // Use dob_cus.Value directly
                    cmd.Parameters.AddWithValue("@iden", cus_idintity.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@occ", cus_occ.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@acc_number", cust_acc_no.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@Datee", cust_date.Value); // Use cust_date.Value directly
                    cmd.Parameters.AddWithValue("@balance", cus_balance.Text.ToString().Trim());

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

                cmd.CommandText = "DELETE FROM customer WHERE ID = @ID";
                cmd.Parameters.AddWithValue("@ID", cust_ID.Text.ToString().Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted Successfully");

                Connection.cn.Close();
                fillgraid();
            }
        }


        private void cus_gender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            cust_ID.Text = "";
            cus_name.Text = "";
            cus_phone.Text = "";
            cust_address.Text = "";
            cus_gender.Text = "";
            dob_cus.Text = "";
            cus_idintity.Text = "";
            cus_occ.Text = "";
            cust_acc_no.Text = "";
            cust_date.Text = "";
            cus_balance.Text = "";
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

