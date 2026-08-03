using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_System
{
    public partial class View : Form
    {
        string sql;
        SqlDataAdapter da;
        DataSet ds;

        public View()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            Connection.cn.Open();
            sql = "select * from transection ";
            da = new SqlDataAdapter(sql, Connection.cn);
            ds = new DataSet(); // Instantiate a new instance of DataSet
            da.Fill(ds, "transection");
            transections rpt = new transections();
            rpt.SetDataSource(ds.Tables[0]);
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.RefreshReport();
            Connection.cn.Close();
        }
    }
}
