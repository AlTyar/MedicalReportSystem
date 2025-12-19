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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user=root;password=;database=medicalreportdb;";
       

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadReports();
            LoadReports2();
        }
        private void LoadReports()
        {

            //try
            //{
            //    using (MySqlConnection conn = new MySqlConnection(connectionString))
            //    {

            //        conn.Open();
            //        string query = "SELECT * FROM deathreportform";
            //        using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
            //        {
            //            DataTable dt = new DataTable();
            //            adapter.Fill(dt);
            //            dataGridView1.DataSource = dt;
            //        }

            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error:from1 " + ex.Message);
            //}
            SearchReports("", "deathreportform", dataGridView1);


        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count >0)//==0
            {
                int reportId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["txtPatientID"].Value);
                
                ViewReportForm viewForm = new ViewReportForm(reportId);
                viewForm.ShowDialog();
                LoadReports();
            }
            else
            {
                MessageBox.Show("Please select a report to view.");
                return;
            }
        }


        //========================================================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string patientName = txtSearchName.Text.Trim();
            if (string.IsNullOrEmpty(patientName))
            {
                MessageBox.Show("الرجاء إدخال اسم المريض للبحث.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // يتم البحث في كلا الجدولين (deathreportform و TravelCriticalForm)
            SearchReports(patientName, "deathreportform", dataGridView1);
            SearchReports(patientName, "TravelCriticalForm", dataGridView4);

            if (dataGridView1.Rows.Count == 0 && dataGridView4.Rows.Count == 0)
            {
                MessageBox.Show($"لم يتم العثور على تقارير للمريض: {patientName}", "نتيجة البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SearchReports(string patientName, string tableName, DataGridView dataGridView)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // افترض أن عمود الاسم هو "txtPatientName" في كلا الجدولين
                    string query = $"SELECT * FROM {tableName} WHERE txtPatientName LIKE @patientName";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // استخدام % للبحث عن تطابق جزئي
                        cmd.Parameters.AddWithValue("@patientName", $"%{patientName}%");
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في البحث في جدول {tableName}: {ex.Message}", "خطأ قاعدة البيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //========================================================================================


        private void LoadReports2()
        {

            //try
            //{
            //    using (MySqlConnection conn = new MySqlConnection(connectionString))
            //    {

            //        conn.Open();
            //        string query = "SELECT * FROM TravelCriticalForm";
            //        using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
            //        {
            //            DataTable dt = new DataTable();
            //            adapter.Fill(dt);
            //            dataGridView4.DataSource = dt;
            //        }

            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error:from1 " + ex.Message);
            //}


            SearchReports("", "TravelCriticalForm", dataGridView4);
        }


        private void btnviewreport2_Click(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count > 0)//==0
            {
                int reportId = Convert.ToInt32(dataGridView4.SelectedRows[0].Cells["txtPatientID"].Value);

                viewreport2 viewForm = new viewreport2(reportId);
                viewForm.ShowDialog();
                //LoadReports();
            }
            else
            {
                MessageBox.Show("Please select a report to view.");
                return;
            }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {

            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            string patientName = txtSearchName.Text.Trim();

            if (string.IsNullOrEmpty(patientName))
            {
                MessageBox.Show("الرجاء إدخال اسم المريض للبحث.");
                return;
            }

            // البحث في جدول deathreportform
            SearchReports(patientName, "deathreportform", dataGridView1);

            // البحث في جدول TravelCriticalForm
            SearchReports(patientName, "TravelCriticalForm", dataGridView4);

            // إذا لم يتم العثور على بيانات
            if (dataGridView1.Rows.Count == 0 && dataGridView4.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد تقارير لهذا المريض.");
            }

        }

    }
}

