using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312757_NguyenNgocBaoThinh
{
    public partial class Form1 : Form
    {
        private QuanLyNhaCungCap qlNhaCungCap;
        public Form1()
        {
            InitializeComponent();
            qlNhaCungCap = new QuanLyNhaCungCap(new DocGhiFileTXT(), "DSNhaCungCap.txt");
            HienThiDanhSach();
        }
        private void HienThiDanhSach()
        {
            lvDSNCC.Items.Clear();
            foreach (var ncc in qlNhaCungCap.LayAllNhaCungCap())
            {
                ListViewItem item = new ListViewItem(ncc.MaNhaCungCap);
                item.SubItems.Add(ncc.MaNhaCungCap);
                item.SubItems.Add(ncc.TenNhaCungCap);
                item.SubItems.Add(ncc.DiaChi);
                item.SubItems.Add(ncc.SoDienThoai);
                item.SubItems.Add(ncc.MoTa);
               
                lvDSNCC.Items.Add(item);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lvDSNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDSNCC.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDSNCC.SelectedItems[0];
                txtMa.Text = item.SubItems[0].Text;
                txtTen.Text = item.SubItems[1].Text;
                txtDiaChi.Text = item.SubItems[2].Text;

                txtSoDienThoai.Text = item.SubItems[3].Text;
                txtMoTa.Text = item.SubItems[4].Text;



            }
        }
    }
}
