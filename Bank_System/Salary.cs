using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class Salary : Form
    {
        public Salary()
        {
            InitializeComponent();
        }





        // 1
        public void fillid()
        {
            Connection.cn.Open();
            string query = " select staffID from Staff";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            SqlDataReader rdr;
            rdr = c.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("staffID", typeof(string));
            dt.Load(rdr);
            Emp_ID.ValueMember = "staffID";
            Emp_ID.DataSource = dt;
            Connection.cn.Close();
        }
        
        
        
        
        string emp_name, emp_position;
       
        
        // 2
        
        
        public void fetchdata()
        {
            Connection.cn.Open();
            string query = "select * from Staff where staffID ='" + Emp_ID.SelectedValue.ToString() + "'";
            SqlCommand c = new SqlCommand(query, Connection.cn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(c);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                emp_name = dr["name"].ToString();
                emp_position = dr["posititon"].ToString();
                Employee_Name.Text = emp_name;
                Position.Text = emp_position;
            }
            Connection.cn.Close();


        }
        



        //  3

        private void Emp_ID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fetchdata();
        }



        // 4 
        
        private int salaryCounter = 1;

        private string GeneratesalaryID()
        {
            Connection.cn.Open();

            string query = "SELECT MAX(salaryID) FROM salary";
            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int highestsalaryID = Convert.ToInt32(result);
                    salaryCounter = highestsalaryID + 1; // Set the counter to the next available ID
                }
                Connection.cn.Close();
            }
            string salaryID = salaryCounter.ToString();
            salaryCounter++; // Increment the counter for the next payment
            return salaryID;

        }

        //   5

        private void button1_Click(object sender, EventArgs e)
        {
            string paymentID = GeneratesalaryID();
            salary_ID.Text = paymentID;

            if (salary_ID.Text == "" || Employee_Name.Text == "" || Emp_ID.Text == "" || amount.Text == "")
            {
                MessageBox.Show("No Empty Filled Accepted");
            }
            else
            {
                string monthpay;
                monthpay = month.Value.Month.ToString() + month.Value.Year.ToString();
                Connection.cn.Open();
                SqlDataAdapter sda = new SqlDataAdapter("select COUNT(*) from salary where staffID = '" + Emp_ID.SelectedValue.ToString() + "' and months = '" + monthpay.ToString() + "'", Connection.cn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    MessageBox.Show("Salary Paid");
                }
                else
                {


                    String query = "INSERT INTO salary VALUES ('" + salary_ID.Text + "', '" + Emp_ID.Text + "', '" + Employee_Name.Text + "', '" + Position.Text + "', '" + monthpay + "','" + amount.Text + "')";
                    SqlCommand cmd = new SqlCommand(query, Connection.cn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Payment Success");

                }
                Connection.cn.Close();
                fillgraid();
            }
        
    }




        //  6

        private void fillgraid()
        {
            string myquery = "select * from salary";
            SqlDataAdapter da = new SqlDataAdapter(myquery, Connection.cn);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            dgv_salary.DataSource = ds.Tables[0];
            dgv_salary.Refresh();
        }



        //  7
        private void button2_Click(object sender, EventArgs e)
        {
            string paymentID = GeneratesalaryID();
            salary_ID.Text = paymentID;
            if (salary_ID.Text == "")
            {
                MessageBox.Show("Enter Salary ID");
            }
            else
            {
                Connection.cn.Open();
                string monthpay;
                monthpay = month.Value.Month.ToString() + month.Value.Year.ToString();
                string query = "UPDATE salary SET staffID = '" + Emp_ID.SelectedValue.ToString() + "',name = '" + Employee_Name.Text + "', posititon = '" + Position.Text + "',   months = '" + monthpay + "', Amount = '" + amount.Text + "' WHERE salaryID = '" + salary_ID.Text + "'";
                SqlCommand cmd = new SqlCommand(query, Connection.cn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Successful Updated");
                Connection.cn.Close();
                fillgraid();

            }
        }

        //   8

        private void button3_Click(object sender, EventArgs e)
        {
            if (salary_ID.Text == "")
            {
                MessageBox.Show("Enter The salary ID");
            }
            else
            {
                Connection.cn.Open();
                string query = "DELETE FROM salary WHERE salaryID = '" + salary_ID.Text + "'";
                SqlCommand cmd = new SqlCommand(query, Connection.cn);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Delete Success");
                }
                else
                {
                    MessageBox.Show("No record found with the specified salary ID");
                }
                Connection.cn.Close();
                fillgraid();
            }
        }



        //   9

        private void dgv_salary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            salary_ID.Text = dgv_salary.CurrentRow.Cells[0].Value.ToString();
            Emp_ID.Text = dgv_salary.CurrentRow.Cells[1].Value.ToString();
            Employee_Name.Text = dgv_salary.CurrentRow.Cells[2].Value.ToString();
            Position.Text = dgv_salary.CurrentRow.Cells[3].Value.ToString();
            DateTime datee;
            if (DateTime.TryParseExact(dgv_salary.CurrentRow.Cells[4].Value.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out datee))
            {
                month.Value = datee;
            }
            else
            {
                // Handle invalid date format
                // For example, show an error message or set a default date
                month.Value = DateTime.Now; // Set a default value or NULL if needed
            }

            amount.Text = dgv_salary.CurrentRow.Cells[5].Value.ToString();
        }

        //  10
        private bool isrecordexist(string str)
        {
            bool b;
            Connection.cn.Open();
            String sql = "Select * from salary where salaryID ='" + str + "'";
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

        //   11

        private void button4_Click(object sender, EventArgs e)
        {
            salary_ID.Text = "";

            Emp_ID.SelectedIndex = -1;
            Employee_Name.Text = "";
            Position.Text = "";
            month.Text = "";
            amount.Text = "";
        }

        //    12
        private void Salary_Load(object sender, EventArgs e)
        {
            fillid();
            fillgraid();
            GeneratesalaryID();

        }
    }
}
