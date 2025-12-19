using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedicalReportSystem
{
    public partial class viewreport2 : Form
    {
        public viewreport2()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user=root;password=;database=medicalreportdb;";

        private int reportId;
        public viewreport2(int id)
        {
            InitializeComponent();
            reportId = id;
        }

        
        private void LoadReportData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM TravelCriticalForm WHERE txtPatientID =  @id LIMIT 1";//limt 1
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", reportId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtPatientID.Text = reader["txtPatientID"].ToString();
                                txtPatientName.Text = reader["txtPatientName"].ToString();


                               
                                txtDoctor.Text = reader["txtDoctor"].ToString();
                                txtDiagnosis.Text = reader["txtDiagnosis"].ToString();
                                txtCause.Text = reader["txtCause"].ToString();

                            }
                            else
                            {
                                MessageBox.Show("التقرير غير موجود  .");
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void viewreport2_Load(object sender, EventArgs e)
        {
            LoadReportData();
        }
    }
}
