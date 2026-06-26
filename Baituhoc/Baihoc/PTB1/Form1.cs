using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PTB1
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bntGiai_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtHSA.Text);
            int b = int.Parse(txtHSB.Text);
            if (a == 0)
            {
                if (b == 0)
                {
                    txtKQ.Text = "Phương trình vô số nghiệm";
                }
                else
                {
                    txtKQ.Text = "Phương trình vô nghiệm";
                }
            }
            else
            {
                double x = -b / (double)a;
                txtKQ.Text = x.ToString();
            }
        }

        private void bntDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
