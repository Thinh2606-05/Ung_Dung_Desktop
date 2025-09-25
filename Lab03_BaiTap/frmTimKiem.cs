using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_BaiTap
{
    public partial class frmTimKiem : Form
    {
        public string keyTim { get; private set; }
        public string TuKhoa { get; private set; }
        public frmTimKiem()
        {
            InitializeComponent();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                MessageBox.Show("Chưa nhập từ khóa tìm kiếm", "Lỗi");
                return;
            }
            if (rdSearchMSSV.Checked)
                keyTim = "MSSV";
            else if (rdSearchTen.Checked)
                keyTim = "Họ tên";
            else if (rdSearchLop.Checked)
                keyTim = "Lớp";
            else
            {
                MessageBox.Show("Chưa chọn loại tìm kiếm", "Lỗi");
                return;
            }
            TuKhoa = txtSearch.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
