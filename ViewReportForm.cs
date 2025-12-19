using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace MedicalReportSystem
{
    public partial class ViewReportForm : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=medicalreportdb;";
       
        private int reportId;
        public ViewReportForm(int id)
        {
            InitializeComponent();
            reportId = id;
        }

        private void ViewReportForm_Load(object sender, EventArgs e)
        {
            LoadReportData();
        }
        private void LoadReportData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM deathreportform WHERE txtPatientID =  @id LIMIT 1";//limt 1
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", reportId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtPatientID.Text = reader["txtPatientID"].ToString();
                                txtPatientName.Text = reader["txtPatientName"].ToString();
                                
                                
                                txtDateOfDeath.Text = reader["txtDateOfDeath"].ToString();
                                txtDoctor.Text = reader["txtDoctor"].ToString();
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
    }
}
