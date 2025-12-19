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
    public partial class MainForm : Form
    {
        private string username;
        private string role;
        public MainForm(string username, string role)
        {
            InitializeComponent();
            this.username = username;
            this.role = role;
            //lblWelcome.Text = $"مرحباً، {username} ({role})";
        }





        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnDeath_Click(object sender, EventArgs e)
        {
            try
            {
                var f = new DeathReportForm();
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void btnICU_Click(object sender, EventArgs e)
        {
            try
            {
                var f = new ICUReportForm();
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void btnDisease_Click(object sender, EventArgs e)
        {
            try
            {
                var f = new DiseaseDescriptionForm();
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void btnTravel_Click(object sender, EventArgs e)
        {
            try
            {
                var f = new TravelCriticalForm();
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnview_Click(object sender, EventArgs e)
        {
            Form1 sh = new Form1();
             sh.ShowDialog();
        }
    }
}
