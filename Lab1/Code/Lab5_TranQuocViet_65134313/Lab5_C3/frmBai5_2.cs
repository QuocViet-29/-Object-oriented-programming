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
    public partial class frmBai5_2 : Form
    {
        public frmBai5_2()
        {
            InitializeComponent();
        }

        private void frmBai5_2_Load(object sender, EventArgs e)
        {
            rdbPtb1.Checked = true;
            txtSoC.Enabled=false;
        }

        private void rdbPtb1_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPtb1.Checked) {
                txtSoC.Enabled = false;
                rdbPtb2.Checked = false;
            }
            else
            {
                 rdbPtb2.Checked = true;
                 txtSoC.Enabled = true;               
            }
        }

        private void btnThucHien_Click(object sender, EventArgs e)
        {
            float a = float.Parse (txtSoA.Text);
            float b = float.Parse(txtSoB.Text);
            if (rdbPtb1.Checked)
            {
                PTB1 pt1 = new PTB1 (a,b);
                txtKetQua.Text= pt1.Giai();
            }
            else
            {
                float c = float.Parse(txtSoC.Text);
                PTB2 pt2 = new PTB2(a, b,c);
                txtKetQua.Text = pt2.Giai();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
