using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Data
{
    public class DatabaseContext
    {
        private readonly string _connectionString = "Server=LAPTOP-2FMQLP8O\\SQLEXPRESS;Database=PrograIIIV1;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
