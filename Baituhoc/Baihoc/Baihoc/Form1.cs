using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Baihoc
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btTinhTong_Click(object sender, EventArgs e)
        {

            int a, b;
            a = int.Parse(txtSoA.Text);
            b = int.Parse(txtSoB.Text);
            //txtTong.Text = (a + b).ToString();
            MessageBox.Show("Tong la " + (a + b).ToString(),"Ket qua",MessageBoxButtons.YesNo,MessageBoxIcon.Information);

        }
    }
}
