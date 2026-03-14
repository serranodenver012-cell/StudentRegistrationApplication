using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.
    VisualStyles.VisualStyleElement.Tab;



















namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August" "September", "October", "November", "December" };
            {
                for (int day = 1; day <= 31; day++)
                {
                    comboBox1.Items.Add(day);
                }
                for (int month = 1; month <= 12; month++)
                {
                    comboBox2.Items.Add(month);
                }
                int currentYear = DateTime.Now.Year;
                for (int year = 1900; year <= currentYear; year++)
                {
                    comboBox3.Items.Add(year);
                }
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
                
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            {
                string lastName = textBox1.Text;
                string firstName = textBox2.Text;
                string middleName = textBox3.Text;
                string gender = "";

                if (radioButton1.Checked)
                {
                    gender = "Male";
                }
                else if (radioButton2.Checked)
                {
                    gender = "Female";
                }
                else
                {
                    gender = "Not specified";
                }
                string day = comboBox1.Text;
                string month = comboBox2.Text;
                string year = comboBox3.Text;
                MessageBox.Show("Student name: " + firstName + "" + middleName + "" + lastName + "\nGender: " + gender + "\nDate of birth: " + day "" + month + "/" + year, "Student Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
            

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
