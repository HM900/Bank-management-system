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
    public partial class Splach : Form
    {
        public Splach()
        {
            InitializeComponent();
        }

        private void header_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Splach_Load(object sender, EventArgs e)
        {

        }
    

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            tim.Text = progressBar1.Value.ToString() + "%";
            progressBar1.Increment(1);
            if (progressBar1.Value == 100)
            {
                timer2.Stop();
                this.Hide();
                Loginform frm = new Loginform();
                frm.Show();
            }
        }
    }
}
