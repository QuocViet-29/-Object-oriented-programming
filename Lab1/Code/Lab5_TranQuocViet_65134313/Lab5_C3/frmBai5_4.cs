using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5_T5
{
    public partial class frmBai5_4: Form
    {
        public frmBai5_4()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtSecurityCode.Clear();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btnHash_Click(object sender, EventArgs e)
        {
            string code = txtSecurityCode.Text;
            string role = "Unknown";
            bool isValid = false;

            // Check access code against valid codes
            switch (code)
            {
                case "2643":
                    role = "Technician";
                    isValid = true;
                    break;
                case "6372":
                    role = "Scientist";
                    isValid = true;
                    break;
                case "9652":
                case "9843":
                    role = "Employee";
                    isValid = true;
                    break;
                case "1947":
                    role = "Boss";
                    isValid = true;
                    break;
            }

            // Log the access attempt
            string logEntry = $"{DateTime.Now:MM/dd/yyyy hh:mm:ss tt} [{role}]";
            lstAccessLog.Items.Add(logEntry);

            // Show message based on validity
            if (isValid)
                MessageBox.Show($"Access granted for {role}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Invalid access code!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);

            // Clear the TextBox after checking
            txtSecurityCode.Clear();
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtSecurityCode.Text += btn.Text;
        }
    }
}
