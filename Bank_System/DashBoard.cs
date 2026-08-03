using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            brnch_name.Text = Connection.branchname;
            user_type.Text = Connection.usertype;

        }

        private void branchesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Branches frm = new Branches();
            frm.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem1_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
                Loginform Form = new Loginform();
                Form.Show();
            }
        }

        private void calculatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("calc");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Branches frm = new Branches();
            frm.Show();
        }

        private void user_type_Click(object sender, EventArgs e)
        {

        }

        private void brnch_name_Click(object sender, EventArgs e)
        {
            //Connection.branchname = brnch.Text;
        }

        private void loansToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void personalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Account frm = new Account();
            frm.Show();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void savingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Customer_infos frm = new Customer_infos();
            frm.Show();
        }

        private void staffToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void loansToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            loan frm = new loan();
            frm.Show();
        }

        private void accountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            BusinessAccount frm = new BusinessAccount();
            frm.Show();
        }

        private void businessToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            loan frm = new loan();
            frm.Show();

        }

        private void allToolStripMenuItem_Click(object sender, EventArgs e)
        {
            View frm = new View();
            frm.Show();
        }
    }
}
