using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginPageForms.Context
{
    public static class AppDbContext
    {
        private const string ConnectionString = "Data Source=PC_Name; initial catalog=DatabaseName; integrated security=true";
            
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

    }

}
