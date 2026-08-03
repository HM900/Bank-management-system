using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class staff_information : Form
    {
        string sql;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataSet ds;
        public staff_information()
        {
            InitializeComponent();
        }

        private void staff_information_Load(object sender, EventArgs e)
        {
            fillgraid();
            GeneratestaffID();

        }
        private void fillgraid()
        {
            sql = "select * from Staff";
            da = new SqlDataAdapter(sql, Connection.cn);
            ds = new DataSet(); // Instantiate a new instance of DataSet
            da.Fill(ds, "Staff");
            dgv_staff.DataSource = ds.Tables["Staff"];
            dgv_staff.Refresh();
        }

        private void dgv_staff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Employee_ID.Text = dgv_staff.CurrentRow.Cells[0].Value.ToString();
            employee_name.Text = dgv_staff.CurrentRow.Cells[1].Value.ToString();
            employee_phone.Text = dgv_staff.CurrentRow.Cells[2].Value.ToString();
            employee_address.Text = dgv_staff.CurrentRow.Cells[3].Value.ToString();
            postition.Text = dgv_staff.CurrentRow.Cells[4].Value.ToString();
            emp_status.Text = dgv_staff.CurrentRow.Cells[5].Value.ToString();
            hiring_date.Text = dgv_staff.CurrentRow.Cells[6].Value.ToString();
        }
        private bool isrecordexist(string str)
        {
            bool b;
            Connection.cn.Open();
            sql = "Select * from Staff where staffID='" + str + "'";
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

        private int staffCounter = 1;

        private string GeneratestaffID()
        {
            Connection.cn.Open();

            string query = "SELECT MAX(staffID) FROM Staff";
            using (SqlCommand command = new SqlCommand(query, Connection.cn))
            {
                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int higheststaffID = Convert.ToInt32(result);
                    staffCounter = higheststaffID + 1; 
                }
                Connection.cn.Close();
            }
            string staffID = staffCounter.ToString();
            staffCounter++; 
            return staffID;

        }
        private void Insert()
        {
            string paymentID = GeneratestaffID();
            Employee_ID.Text = paymentID;
            Connection.cn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandType = CommandType.Text;
            cmd.Connection = Connection.cn;

            cmd.CommandText = "INSERT INTO Staff (staffID,name,phone,address_,posititon,status_,hiring_date) " +
                      "VALUES (@staffID,@name, @phone,@address_,@posititon,@status_,@hiring_date)";

            cmd.Parameters.AddWithValue("@staffID", Employee_ID.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@name", employee_name.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@phone", employee_phone.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@address_", employee_address.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@posititon", postition.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@status_", emp_status.Text.ToString().Trim());
            cmd.Parameters.AddWithValue("@hiring_date", DateTime.Parse(hiring_date.Text.ToString().Trim()));

            cmd.ExecuteNonQuery();
            MessageBox.Show("Record Saved Successfully");

            Connection.cn.Close();
            fillgraid();
        }
        private void update()
        {
            string paymentID = GeneratestaffID();
            Employee_ID.Text = paymentID;


            DialogResult rs;
            rs = MessageBox.Show("Are You Sure You want To update it!", "HMS", MessageBoxButtons.YesNo);
            if (rs == DialogResult.Yes)
            {
                try
                {
                    //string Booked = (yes_room.Checked ? "Yes" : "No");
                    Connection.cn.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = Connection.cn;

                    cmd.CommandText = "UPDATE Staff SET name = @name, phone = @phone, address_ = @address_, posititon = @posititon, status_ = @status_, hiring_date = @hiring_date WHERE staffID = @staffID";


                    cmd.Parameters.AddWithValue("@staffID", Employee_ID.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@name", employee_name.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@phone", employee_phone.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@address_", employee_address.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@posititon", postition.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@status_", emp_status.Text.ToString().Trim());
                    cmd.Parameters.AddWithValue("@hiring_date", DateTime.Parse(hiring_date.Text.ToString().Trim()));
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
                //string Booked = (yes_room.Checked ? "Yes" : "No");
                Connection.cn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.Text;
                cmd.Connection = Connection.cn;

                cmd.CommandText = "DELETE FROM Staff WHERE staffID = @staffID";

                cmd.Parameters.AddWithValue("@staffID", Employee_ID.Text.ToString().Trim());


                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Deleted Successfully");

                Connection.cn.Close();
                fillgraid();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Employee_ID.Text = "";
            employee_name.Text = "";
            employee_phone.Text = "";
            employee_address.Text = "";
            postition.SelectedIndex = -1;
            emp_status.SelectedIndex = -1;
            hiring_date.Text = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            DashBoard frm = new DashBoard();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Insert();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            update();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            delete();
        }
    }
}
