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
    public partial class loan : Form
    {
        string sql;
        //SqlCommand cmd;
        //SqlDataReader dr;
        SqlDataAdapter da;
        DataSet ds;
        public loan()
        {
            InitializeComponent();
        }

        private void loan_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashBoard frm = new DashBoard();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            zo_name.Text = "";
            ac_no.Text = "";
            cu_ids.Text = "";
            cu_name.Text = "";
            cu_phone.Text = "";
            cu_add.Text = "";
            cu_ide.Text = "";
            cu_inc.Text = "";
            cu_date.Text = "";
            amount.Text = "";
            cu_advance.Text = "";
            cu_years.Text = "";

            dgv_loan.DataSource = null;
        }
         private void dgv_loan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ac_no.Text = dgv_loan.CurrentRow.Cells[0].Value.ToString();
            zo_name.Text = dgv_loan.CurrentRow.Cells[1].Value.ToString();
            cu_ids.Text = dgv_loan.CurrentRow.Cells[2].Value.ToString();
            cu_name.Text = dgv_loan.CurrentRow.Cells[3].Value.ToString();
            cu_phone.Text = dgv_loan.CurrentRow.Cells[4].Value.ToString();
            cu_add.Text = dgv_loan.CurrentRow.Cells[5].Value.ToString();
            cu_ide.Text = dgv_loan.CurrentRow.Cells[6].Value.ToString();
            cu_inc.Text = dgv_loan.CurrentRow.Cells[6].Value.ToString();
            cu_date.Text = dgv_loan.CurrentRow.Cells[7].Value.ToString();

            cu_amount.Text = dgv_loan.CurrentRow.Cells[8].Value.ToString();
            cu_advance.Text = dgv_loan.CurrentRow.Cells[9].Value.ToString();
            cu_interest.Text = dgv_loan.CurrentRow.Cells[10].Value.ToString();
            cu_years.Text = dgv_loan.CurrentRow.Cells[12].Value.ToString();
            

            amount.Text = dgv_loan.CurrentRow.Cells[13].Value.ToString();
            monthly.Text = dgv_loan.CurrentRow.Cells[14].Value.ToString();
            yearly.Text = dgv_loan.CurrentRow.Cells[15].Value.ToString();
            precent.Text = dgv_loan.CurrentRow.Cells[16].Value.ToString();
            inter.Text = dgv_loan.CurrentRow.Cells[17].Value.ToString();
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


        //private void update()
        //{
        //    DialogResult rs;
        //    rs = MessageBox.Show("Are You Sure You want To update it!", "HMS", MessageBoxButtons.YesNo);
        //    if (rs == DialogResult.Yes)
        //    {
        //        try
        //        {
        //            Connection.cn.Open();
        //            SqlCommand cmd = new SqlCommand();
        //            cmd.CommandType = CommandType.Text;
        //            cmd.Connection = Connection.cn;

        //            cmd.CommandText = "UPDATE loan_table SET acc_number = @acc_number, ID = @ID, name = @name, comp_name = @comp_name ,phone = @phone, address_ = @address_, iden = @iden,income= @income, Datee = @Datee, amount =@amount, advance= @advance, years=@years, total_required =@total_required,monthly_required=@monthly_required, yearly_required = @yearly_required, advance_percentage =@advance_percentage, interest=@interest WHERE loan_id = @loan_id";

        //            cmd.Parameters.AddWithValue("@loan_id", loa.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@acc_number", ac_no.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@ID", cu_ids.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@name", cu_name.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@comp_name", comp_name.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@phone", cu_phone.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@address_", cu_add.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@iden", cu_ide.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@income", cu_inc.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@Datee", DateTime.Parse(cu_date.Text.ToString().Trim()));

        //            cmd.Parameters.AddWithValue("@amount", cu_amount.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@advance", cu_advance.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@years", cu_years.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@total_required", amount.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@monthly_required", monthly.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@yearly_required", yearly.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@advance_percentage", precent.Text.ToString().Trim());
        //            cmd.Parameters.AddWithValue("@interest", inter.Text.ToString().Trim());
        //            cmd.ExecuteNonQuery();
        //            MessageBox.Show("Record Updated Successfully");
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("Error: " + ex.Message);
        //        }
        //        finally
        //        {
        //            Connection.cn.Close();
                  
        //        }
        //    }
        //}
        

        private void button2_Click_1(object sender, EventArgs e)
        {
            delete();
        }
        string loan_id, acc_number, ID, name, co_name, phone, address_, iden, income, Datee, amountt, advance, years, total_required, monthly_required, yearly_required, advance_percentage, interest;
        public void fetchdata()
        {
            string query = "select * from bus_acc where acc_number = @searchValue OR comp_name = @searchValues";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            c.Parameters.AddWithValue("@searchValue", ac_no.Text.Trim());
            c.Parameters.AddWithValue("@searchValues", zo_name.Text.Trim());

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(c);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                loan_id = dr["loan_id"].ToString();
                acc_number = dr["acc_number"].ToString();
                ID = dr["ID"].ToString();
                name = dr["name"].ToString();
                co_name = dr["comp_name"].ToString();
                phone = dr["phone"].ToString();
                address_ = dr["address_"].ToString();
                iden = dr["iden"].ToString();
                income = dr["income"].ToString();
                Datee = dr["Datee"].ToString();
                amountt = dr["amount"].ToString();
                advance = dr["advance"].ToString();
                years = dr["years"].ToString();
                total_required = dr["total_required"].ToString();
                monthly_required = dr["monthly_required"].ToString();
                yearly_required = dr["yearly_required"].ToString();
                advance_percentage = dr["advance_percentage"].ToString();
                interest = dr["interest"].ToString();
                loa.Text = loan_id;
                ac_no.Text = acc_number;
                cu_ids.Text = ID;
                cu_name.Text = name;
                zo_name.Text = co_name;
                cu_phone.Text = phone;
                cu_add.Text = address_;
                cu_ide.Text = iden;
                cu_inc.Text = income;
                cu_date.Text = Datee;
                cu_amount.Text = amountt;
                cu_advance.Text = advance;
                cu_years.Text = years;
                amount.Text = total_required;
                monthly.Text = monthly_required;
                yearly.Text = yearly_required;
                precent.Text = advance_percentage;
                inter.Text = interest;
            }
            else
            {
                // Handle the case when no matching records are found
                MessageBox.Show("No matching records found.");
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

                cmd.CommandText = "DELETE FROM loan_table WHERE loan_id = @loan_id";
                cmd.Parameters.AddWithValue("@ID", cu_ids.Text.ToString().Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted Successfully");

                Connection.cn.Close();

            }
        }
        private void fillgraid()
        {
            sql = "select * from loan_table";
            da = new SqlDataAdapter(sql, Connection.cn);
            ds = new DataSet(); // Instantiate a new instance of DataSet
            da.Fill(ds, "loan_table");
            dgv_loan.DataSource = ds.Tables["loan_table"];
            dgv_loan.Refresh();
        }
        private int loanCounter = 1;

        private string GenerateloantID()
        {
            Connection.cn.Open();

            string query = "SELECT MAX(loan_id) FROM loan_table";
            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int highestloanID = Convert.ToInt32(result);
                    loanCounter = highestloanID + 1; // Set the counter to the next available ID
                }
                Connection.cn.Close();
            }
            string loanID = loanCounter.ToString();
            loanCounter++; // Increment the counter for the next payment
            return loanID;

        }

        private void Insert()
        {   
            string loanno = GenerateloantID();
            loa.Text = loanno;
            //Connection.cn.Open();
            //SqlCommand cmd = new SqlCommand();
            //cmd.CommandType = CommandType.Text;
            //cmd.Connection = Connection.cn;

            //cmd.CommandText = @"INSERT INTO loan_table (loan_id, acc_number, ID, name, comp_name, phone, address_, iden, income, Datee, amount, advance, years, total_required, monthly_required, yearly_required, advance_percentage, interest)
            //        VALUES (@loan_id, @acc_number, @ID, @name, @comp_name, @phone, @address_, @iden, @income, @Datee, @amount, @advance, @years, @total_required, @monthly_required, @yearly_required, @advance_percentage, @interest)";



            //cmd.Parameters.AddWithValue("@loan_id", loa.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@acc_number", ac_no.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@ID", cu_ids.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@name", cu_name.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@comp_name", comp_name.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@phone", cu_phone.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@address_", cu_add.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@iden", cu_ide.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@income", cu_inc.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@Datee", DateTime.Parse(cu_date.Text.ToString().Trim()));

            //cmd.Parameters.AddWithValue("@amount", cu_amount.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@advance", cu_advance.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@years", cu_years.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@total_required", amount.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@monthly_required", monthly.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@yearly_required", yearly.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@advance_percentage", precent.Text.ToString().Trim());
            //cmd.Parameters.AddWithValue("@interest", inter.Text.ToString().Trim());
            //try
            //{
            //    cmd.ExecuteNonQuery();
            //    MessageBox.Show("Record Saved Successfully");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error: " + ex.Message);

            //}

            //Connection.cn.Close();
            //fillgraid();
            string accountNumber = ac_no.Text.Trim();
            string name = zo_name.Text.Trim();

            Connection.cn.Open();
            fetchdata();

            DataTable dt = new DataTable();

            string query = "SELECT * FROM loan_table WHERE acc_number = @accountNumber OR acc_number = @acc_number";
            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                command.Parameters.AddWithValue("@accountNumber", accountNumber);
                command.Parameters.AddWithValue("@acc_number", name);
                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(dt);
            }

            if (dt.Rows.Count > 0)
            {
                dgv_loan.DataSource = dt;
            }
            else
            {
                dgv_loan.DataSource = null;
                MessageBox.Show("No matching records found.");
            }
            }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Insert();
        }

        private void button2_Click(object sender, EventArgs e)
        {
       
        }
    }
}





