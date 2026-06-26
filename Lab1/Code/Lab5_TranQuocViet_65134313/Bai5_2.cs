using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5_TranQuocViet_65134313
{
    public partial class Bai5_2: Form
    {
        public Bai5_2()
        {
            InitializeComponent();
        }

        private void Bai5_2_Load(object sender, EventArgs e)
        {
            btnptb1.Checked = true;
            btnPTB2.Checked = false;
            txthsc.Enabled = false;
        }

        private void btnptb1_CheckedChanged(object sender, EventArgs e)
        {
            if (btnptb1.Checked == true)
            {
                btnPTB2.Checked = false;
                txthsc.Enabled = false;
            }
            else
            {
               btnPTB2.Checked = true;
                txthsc.Enabled = true;
            }
        }

        private void btnThuchien_Click(object sender, EventArgs e)
        {
            float a = float.Parse(txthsa.Text);
            float b = float.Parse(txthsb.Text);
            if (btnptb1.Checked == true)
            {
                PTB1 ptb1 = new PTB1(b, a);
                txtKQ.Text = ptb1.Giai();
            }
            else
            {
                float c = float.Parse(txthsc.Text);
                PTB2 ptb2 = new PTB2(a, b, c);
                txtKQ.Text = ptb2.Giai();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
