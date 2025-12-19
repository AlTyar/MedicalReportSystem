using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

namespace MedicalReportSystem
{
    public partial class DiseaseDescriptionForm : Form
    {
        string connectionString = "server=localhost;user=root;password=;database=medicalreportdb";

        public DiseaseDescriptionForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var doc = new XElement("DiseaseDescriptionForm",
                    new XElement("GeneratedAt", DateTime.Now.ToString()),
                            new XElement("PatientName", txtPatientName.Text),
                            new XElement("PatientID", txtPatientID.Text),
                            new XElement("Diagnosis", txtDiagnosis.Text),
                            new XElement("Cause", txtCause.Text),
                new XElement("Hospital", txtHospital.Text),
                new XElement("Doctor", txtDoctor.Text)
                );
                var fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}.xml";
                XmlStorage.SaveReport(fileName, doc);
                MessageBox.Show("تم حفظ التقرير بنجاح");
                this.Close();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
            }


            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO diseasedescriptionform (txtPatientID,txtPatientName, txtDiagnosis, txtDoctor,txtCause) " +
                                   "VALUES  (@txtPatientID , @txtPatientName, @txtDiagnosis, @txtDoctor, @txtCause)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("txtPatientID", txtPatientID.Text);
                        cmd.Parameters.AddWithValue("txtPatientName", txtPatientName.Text);
                        cmd.Parameters.AddWithValue("txtDiagnosis", txtDiagnosis.Text);
                        cmd.Parameters.AddWithValue("@txtDoctor", txtDoctor.Text);
                        cmd.Parameters.AddWithValue("@txtCause", txtCause.Text);
                        cmd.ExecuteNonQuery();


                    }
                }
                MessageBox.Show("تم حفظ التقرير في قاعدة البيانات بنجاح");


            }
            catch (Exception ex)
            {
                MessageBox.Show("خطاء" + ex.Message);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DiseaseDescriptionForm_Load(object sender, EventArgs e)
        {

        }

        private void txtPatientName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
