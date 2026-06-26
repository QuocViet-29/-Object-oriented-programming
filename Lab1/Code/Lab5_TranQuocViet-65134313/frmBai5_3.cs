using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Lab5_T5
{
    public partial class frmBai5_3 : Form
    {
        List<DienThoai> ls = new List<DienThoai>();
        string path = "";

        public frmBai5_3()
        {
            InitializeComponent();
        }

        void Doc_File()
        {
            ls.Clear();
            using (var sr = new StreamReader(@"D:\LaptrinhHDT\Lab1\Code\Lab5_TranQuocViet-65134313\tailieu.txt"))
            {
                while (sr.Peek() >= 0)
                {
                    string ma = sr.ReadLine();
                    string hieu = sr.ReadLine();
                    float gia = float.Parse(sr.ReadLine());
                    string anh = sr.ReadLine();
                    ls.Add(new DienThoai(ma, hieu, gia, anh));
                }
            }
        }

        private void frmBai5_3_Load(object sender, EventArgs e)
        {
            Doc_File();
            dgvDanhSach.DataSource = ls;
        }

        private void picAnh_Click(object sender, EventArgs e)
        {
            using (var d = new OpenFileDialog { Filter = "Image files|*.jpg;*.jpeg;*.jfif;*.png" })
            {
                if (d.ShowDialog() == DialogResult.OK)
                {
                    path = d.FileName;
                    picAnh.Image = Image.FromFile(path);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtSoA.Text;
            string nhan = cmbNhanHieu.Text;
            float giaNhap = float.Parse(txtSoB.Text);
            DienThoai newphone = new DienThoai(ma, nhan, giaNhap, path);
            ls.Add(newphone);
            //Cap nhat lai data gird
            dgvDanhSach.DataSource = null;
            dgvDanhSach.DataSource = ls;
            //Xoa textbox
            txtSoB.Clear();
            txtSoA.Text = "";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maso = txtSoA.Text;
            var index = ls.FindIndex(p => p.maSo == maso);
            if (index >= 0)
            {
                ls.RemoveAt(index);
                dgvDanhSach.DataSource = null;
                dgvDanhSach.DataSource = ls;
                txtSoA.Clear();
            }
            else
                MessageBox.Show("Điện thoại không tồn tại!", "Thông báo");
        }

        private void btnTinhGB_Click(object sender, EventArgs e)
        {
            var p = ls.Find(i => i.maSo == txtSoA.Text);
            if (p != null)
                btnTinhGB.Text = p.TinhGB().ToString("N2");
            else
                MessageBox.Show("Điện thoại không tồn tại!", "Thông báo");
            txtSoA.Clear();
        }

        private void btnSapXep_Click(object sender, EventArgs e)
        {
            ls.Sort();
            dgvDanhSach.DataSource = null;
            dgvDanhSach.DataSource = ls;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            using (var sw = new StreamWriter("D:\LaptrinhHDT\Lab1\Code\Lab5_TranQuocViet-65134313\tailieu.txt"))
            {
                foreach (var p in ls)
                {
                    sw.WriteLine(p.maSo);
                    sw.WriteLine(p.nhanHieu);
                    sw.WriteLine(p.giaNhap);
                    sw.WriteLine(p.hinhAnh);
                }
            }
            Close();
        }
    }
}