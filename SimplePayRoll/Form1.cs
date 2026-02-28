using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimplePayRoll
{
    public partial class dgvSchedule : Form
    {
        public dgvSchedule()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                double creditUnits = double.TryParse(txtCreditUnits.Text, out double u) ? u : 0;
                double ratePerUnit = 500;
                double labFee = double.TryParse(txtLabFee.Text, out double l) ? l : 0;
                double compFee = double.TryParse(txtCompLabFee.Text, out double c) ? c : 0;

        
                double tuition = creditUnits * ratePerUnit;
                double totalFees = tuition + labFee + compFee;

        
                txtTuitionFee.Text = tuition.ToString("N2");
                txtTotalTuitionAndFees.Text = totalFees.ToString("N2");

                

                txtCourseNumber.Focus();

                MessageBox.Show("Course added to schedule and fees updated!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: Please check if your TextBox names match the code! " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
     
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
            }
            txtStudentName.Focus();
        }

  
        private void txtCreditUnits_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(txtCreditUnits.Text, out double units))
            {
                double ratePerUnit = 600.00;
                double totalTuition = units * ratePerUnit;
                txtTotalTuition.Text = totalTuition.ToString("N2");
            }
            else
            {
                txtTotalTuition.Text = "0.00";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}