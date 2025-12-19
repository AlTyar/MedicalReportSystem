using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace MedicalReportSystem
{
    public  static class db
    {
        private static string connStr =
           "server=localhost;user=root;password=;database=medicalreportdb;";

        public static MySqlConnection GetConnection()
        {
            
            return new MySqlConnection(connStr);

        }
    }
}
