using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class Transactions : Form
    {
        public Transactions()
        {
            InitializeComponent();
        }

        private void Transactions_Load(object sender, EventArgs e)
        {

        }


        //  1
        int Balance;
        public void CheckBalance()
        {
            Connection.cn.Open();
            string query = "select * from customer where acc_number ='" + ch_text.Text + "'";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(c);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                ch_label.Text = dr["balance"].ToString();
                Balance = Convert.ToInt32(dr["balance"].ToString());
            }
            Connection.cn.Close();
        }








        // 2
        private void ch_btn_Click(object sender, EventArgs e)
        {
            if (ch_text.Text == "")
            {
                MessageBox.Show("Enter Account Number");
            }
            else
            {
                CheckBalance();
                if (ch_label.Text == "Check your Balance")
                {
                    MessageBox.Show("Account not found");
                    ch_text.Text = "";
                }
            }
        }

        //  5
        private void Deposit()
        {
            try
            {
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand("Insert into transection(tID,tname,tdate,tamount,taccnumber)values(@TID,@TN,@TD,@TA,@TAC)", Connection.cn);
                cmd.Parameters.AddWithValue("@TID", 1);
                cmd.Parameters.AddWithValue("@TN", "Daeposit");
                cmd.Parameters.AddWithValue("@TD", DateTime.Now.Date);
                cmd.Parameters.AddWithValue("@TA", amount_deposit.Text);
                cmd.Parameters.AddWithValue("@TAC", ac_no_deposit.Text);
                cmd.ExecuteNonQuery();
                Connection.cn.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Error: " + Ex.Message);
                Connection.cn.Close();
            }
        }

        // 7
        private void Withdraw()
        {
            try
            {
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand("Insert into transection(tname,tdate,tamount,taccnumber)values(@TN,@TD,@TA,@TAC)", Connection.cn);
                //cmd.Parameters.AddWithValue("@TID", 3);
                cmd.Parameters.AddWithValue("@TN", "Withdraw");
                cmd.Parameters.AddWithValue("@TD", DateTime.Now.Date);
                cmd.Parameters.AddWithValue("@TA", amount_draw.Text);
                cmd.Parameters.AddWithValue("@TAC", ac_no_drow.Text);
                cmd.ExecuteNonQuery();
                Connection.cn.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Error: " + Ex.Message);
                Connection.cn.Close();
            }
        }

        //  3
        private void dep_btn_Click(object sender, EventArgs e)
        {
            if (ac_no_deposit.Text == "" || amount_deposit.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                Deposit();
                GetNewBalance();
                int newbalance = Balance + Convert.ToInt32(amount_deposit.Text);
                try
                {
                    Connection.cn.Open();
                    SqlCommand cmd = new SqlCommand("Update customer set balance =@AB where acc_number=@AcKey", Connection.cn);
                    cmd.Parameters.AddWithValue("@AB", newbalance);
                    cmd.Parameters.AddWithValue("@AcKey", ac_no_deposit.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Money Deposit");
                    amount_deposit.Text = "";
                    ac_no_deposit.Text = "";
                    ch_label.Text = "Check your Balance";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    Connection.cn.Close();

                }

            }
        }
        //   4
        private void GetNewBalance()
        {
            Connection.cn.Open();
            string query = "select * from customer where balance ='" + ch_text.Text + "'";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(c);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                //ch_label.Text = dr["name"].ToString();
                Balance = Convert.ToInt32(dr["balance"].ToString());

            }
            Connection.cn.Close();


        }

        //  6
        private void draw_btn_Click(object sender, EventArgs e)
        {
            if (ac_no_drow.Text == "" || amount_draw.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {

                GetNewBalance();
                Withdraw();

                if (Balance < Convert.ToInt32(amount_draw.Text))
                {
                    MessageBox.Show("Insufisiant Balance");
                }
                else
                {
                    int newbalance = Balance - Convert.ToInt32(amount_draw.Text);
                    try
                    {
                        Connection.cn.Open();
                        SqlCommand cmd = new SqlCommand("Update customer set balance =@AB where acc_number=@AcKey", Connection.cn);
                        cmd.Parameters.AddWithValue("@AB", newbalance);
                        cmd.Parameters.AddWithValue("@AcKey", ac_no_drow.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Money Withdrawn");
                        amount_draw.Text = "";
                        ac_no_drow.Text = "";
                        ch_label.Text = "Check your Balance";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                    finally
                    {
                        Connection.cn.Close();

                    }
                }


            }
        }
        //  8
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (from.Text == "")
            {
                MessageBox.Show("Enter Source Account");
            }
            else
            {
                Connection.cn.Open();
                SqlDataAdapter ff = new SqlDataAdapter("select count(*) from customer where acc_number ='" + from.Text + "'", Connection.cn);
                DataTable dt = new DataTable();
                ff.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    //am_from.Text = "Rs";
                    CheckAvaBalance();
                    Connection.cn.Close();
                }
                else
                {
                    MessageBox.Show("Account Does not Exist");
                    from.Text = "";
                }
                Connection.cn.Close();


            }
        }

        //   9
        public void CheckAvaBalance()
        {
            //Connection.cn.Open();
            string query = "select * from customer where acc_number ='" + from.Text + "'";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(c);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                am_from.Text = "Rs" + dr["balance"].ToString();
                Balance = Convert.ToInt32(dr["balance"].ToString());
            }
            //Connection.cn.Close();
        }
        //  10
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (to.Text == "")
            {
                MessageBox.Show("Enter Destination Account");
            }
            else
            {
                Connection.cn.Open();
                SqlDataAdapter ff = new SqlDataAdapter("select count(*) from customer where acc_number ='" + to.Text + "'", Connection.cn);
                DataTable dt = new DataTable();
                ff.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    //am_from.Text = "Rs";
                    //CheckAvaBalance();
                    MessageBox.Show("Account found");
                    if (from.Text == to.Text)
                    {
                        MessageBox.Show("The both Accounts are same ");
                        to.Text = "";
                    }
                    Connection.cn.Close();
                }
                else
                {
                    MessageBox.Show("Account Does not Exist");
                    to.Text = "";
                }
                Connection.cn.Close();


            }
        }
        //  11


        private void Transfer()
        {
            try
            {
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand("Insert into transfertbl(tfsrc,tfdest,tfamount,tfdate)values(@SR,@DS,@AM,@DA)", Connection.cn);
                //cmd.Parameters.AddWithValue("@TID", 1);
                cmd.Parameters.AddWithValue("@SR", from.Text);
                cmd.Parameters.AddWithValue("@DS", to.Text);
                cmd.Parameters.AddWithValue("@AM", amount_transfer.Text);
                cmd.Parameters.AddWithValue("@DA", DateTime.Now.Date);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Money Transfared");
                Connection.cn.Close();
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Error: " + Ex.Message);
                Connection.cn.Close();
            }
        }
        //   12
        private void transfer_btn_Click(object sender, EventArgs e)
        {
            if (from.Text == "" || to.Text == "" || amount_transfer.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else if(Convert.ToInt16(amount_transfer.Text)>Balance)
            {

                MessageBox.Show("Insufisiant Balance");
            }
            else
            {
                Transfer();
                Substracbalance();
                AddBala();
            }
        }


        private void Substracbalance()
        {
            GetNewBalance();
            int newbalance = Balance - Convert.ToInt32(amount_transfer.Text);
            try
            {
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand("Update customer set balance =@AB where acc_number=@AcKey", Connection.cn);
                cmd.Parameters.AddWithValue("@AB", newbalance);
                cmd.Parameters.AddWithValue("@AcKey", from.Text);
                cmd.ExecuteNonQuery();
                //MessageBox.Show("Money Deposit");
                //amount_deposit.Text = "";
                //ac_no_deposit.Text = "";
                //ch_label.Text = "Check your Balance";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Connection.cn.Close();

            }
        }


        private void AddBala()
        {
            GetNewBalance();
            int newbalance = Balance + Convert.ToInt32(amount_transfer.Text);
            try
            {
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand("Update customer set balance =@AB where acc_number=@AcKey", Connection.cn);
                cmd.Parameters.AddWithValue("@AB", newbalance);
                cmd.Parameters.AddWithValue("@AcKey", to.Text);
                cmd.ExecuteNonQuery();
                //MessageBox.Show("Money Deposit");
                //amount_deposit.Text = "";
                //ac_no_deposit.Text = "";
                //ch_label.Text = "Check your Balance";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Connection.cn.Close();

            }
        }
    }

    }





      




    

