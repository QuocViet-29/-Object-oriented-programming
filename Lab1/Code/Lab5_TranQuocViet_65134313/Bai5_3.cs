using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5_TranQuocViet_65134313
{
    public partial class Bai5_3 : Form
    {
        List<DienThoai> ls;
        string path = ""; // luu duong dan hinh anh
        public Bai5_3()
        {
            InitializeComponent();
        }
        //doc du lieu tu file vao list
        void Doc_file()
        {
            ls = new List<DienThoai>();
            FileStream f = new FileStream(@"D:\LaptrinhHDT\Lab1\Code\Phone.txt", FileMode.Open);
            StreamReader sr = new StreamReader(f);
            string line; //luu tung dong du lieu doc ra tu file
            while ((line = sr.ReadLine()) != null)
            {
                string ma = line;
                string hieu = sr.ReadLine();
                float gia = float.Parse(sr.ReadLine());
                string hinh = sr.ReadLine();
                DienThoai dt = new DienThoai(ma, hieu, gia, hinh);
                ls.Add(dt);
            }
            f.Close();
        }
        private void Bai5_3_Load(object sender, EventArgs e)
        {
            Doc_file();
            //dua du lieu tu list vao datafrid
            dgvDanhsach.DataSource = ls;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image File|*.jpg";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                path = dlg.FileName; //duong dan toi file
                picHinhAnh.ImageLocation = path;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaSo.Text;
            string hieu = cmbNhanHieu.Text;
            float gia = float.Parse(txtGiaNhap.Text);
            DienThoai dt = new DienThoai(ma, hieu, gia, path);
            ls.Add(dt);
            //Cap nhat lai datagrid
            dgvDanhsach.DataSource = null;
            dgvDanhsach.DataSource = ls;
            //xoa textbox
            txtMaSo.Clear();
            txtGiaNhap.Text="";

        }
    }
}
