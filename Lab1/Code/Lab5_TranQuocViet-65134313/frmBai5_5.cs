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
    public partial class frmBai5_5 : Form
    {
        public frmBai5_5()
        {
            InitializeComponent();
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 frm=new Form1();
            frm.ShowDialog();
        }

        private void bài52ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBai5_2 frm=new frmBai5_2();
            frm.Show();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
