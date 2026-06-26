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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTenTN.Text == "123abc" && txtMatKhau.Text == "abc")
                Close();
            else
               if (MessageBox.Show("Thông tin đăng nhập không hợp lệ!\nBan có muốn nhập lại không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes) 
            {
                txtTenTN.Text = "";
                txtMatKhau.Clear();
            }
            else
                Close();
        }
    }
}
