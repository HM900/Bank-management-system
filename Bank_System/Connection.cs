using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Bank_System
{
    class Connection
    {
        public static SqlConnection cn = new SqlConnection("Data Source=DESKTOP-K9IEAQA\\SQLEXPRESS;Initial Catalog=Banksystem;Integrated Security=True");
        public static string branchname = "";
        public static string usertype = "";

    }
}




