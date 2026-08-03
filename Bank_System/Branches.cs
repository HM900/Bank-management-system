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
    public partial class Branches : Form
    {
        public Branches()
        {
            InitializeComponent();
        }

        private void Branches_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (brnch.SelectedItem == null)
            {
                
                MessageBox.Show("Not allowed to be empty");
            }
            else
            {
                Connection.branchname = brnch.Text;
                this.Hide();
                DashBoard frm = new DashBoard();
                frm.Show();
            }
        }
    }
}
