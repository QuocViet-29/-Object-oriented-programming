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
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDN_Click(object sender, EventArgs e)
        {
            if (txtTen.Text == "123abc" && txtMK.Text=="abc")
                Close();
            else
               if((MessageBox.Show("Sai tên truy cập hoặc mật khẩu\nBạn có muốn đăng nhập lại không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error)) == DialogResult.Yes)
                {
                     //xoa du lieu 
                    txtTen.Clear();
                    txtMK.Clear();
                }
               else
                {
                Close();
                }
        }
    }
}
