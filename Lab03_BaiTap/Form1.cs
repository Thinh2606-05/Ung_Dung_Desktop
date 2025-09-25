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

namespace Lab03_BaiTap
{
    public partial class Form1 : Form
    {
        private StudentManager qlSinhVien;
        public Form1()
        {
            InitializeComponent();
            qlSinhVien = new StudentManager(new DocGhiFileTXT(), "students.txt");
            HienThiDanhSach();
        }
        private void HienThiDanhSach()
        {
            lvDSSV.Items.Clear();
            foreach (var sv in qlSinhVien.LayAllSinhVien())
            {
                ListViewItem item = new ListViewItem(sv.MSSV);
                item.SubItems.Add(sv.HoTenLot);
                item.SubItems.Add(sv.Ten);
                item.SubItems.Add(sv.NgaySinh.ToString("dd/MM/yyyy"));
                item.SubItems.Add(sv.Lop);
                item.SubItems.Add(sv.SoCMND);
                item.SubItems.Add(sv.SDT);
                item.SubItems.Add(sv.DiaChi);
                item.SubItems.Add(sv.GioiTinh);
                item.SubItems.Add(string.Join(", ", sv.MonHoc));
                lvDSSV.Items.Add(item);
            }
        }
        private void HienthiDanhSachTim(List<Student> dssv)
        {
            lvDSSV.Items.Clear();
            foreach (var sv in dssv)
            {
                ListViewItem item = new ListViewItem(sv.MSSV);
                item.SubItems.Add(sv.HoTenLot);
                item.SubItems.Add(sv.Ten);
                item.SubItems.Add(sv.NgaySinh.ToString("dd/MM/yyyy"));
                item.SubItems.Add(sv.Lop);
                item.SubItems.Add(sv.SoCMND);
                item.SubItems.Add(sv.SDT);
                item.SubItems.Add(sv.DiaChi);
                item.SubItems.Add(sv.GioiTinh);
                item.SubItems.Add(string.Join(", ", sv.MonHoc));
                lvDSSV.Items.Add(item);
            }
        }
        private bool KiemTraNhap()
        {
            if (string.IsNullOrWhiteSpace(mtbMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtbHoTenLot.Text) ||
                string.IsNullOrWhiteSpace(txtbTen.Text) ||
                string.IsNullOrWhiteSpace(cbbLop.Text) ||
                string.IsNullOrWhiteSpace(mtbCMND.Text) ||
                string.IsNullOrWhiteSpace(mtbSDT.Text) ||
                string.IsNullOrWhiteSpace(txtbDiaChi.Text) ||
                (!rdNam.Checked && !rdNu.Checked) ||
                clbMonHoc.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi");
                return false;
            }
            if (mtbMSSV.Text.Length != 7 ||
                mtbCMND.Text.Length != 9 ||
                mtbSDT.Text.Length != 10)
            {
                MessageBox.Show("MSSV = 7 số, CMND = 9 số, SDT = 10 số", "Lỗi");
                return false;
            }
            return true;
        }
        private void lvDSSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvDSSV.SelectedItems.Count > 0)
            {
                ListViewItem item = lvDSSV.SelectedItems[0];
                mtbMSSV.Text = item.SubItems[0].Text;
                txtbHoTenLot.Text = item.SubItems[1].Text;
                txtbTen.Text = item.SubItems[2].Text;
                dtpNgaySinh.Value = DateTime.ParseExact(item.SubItems[3].Text,"dd/MM/yyyy", null);
                cbbLop.Text = item.SubItems[4].Text;
                mtbCMND.Text = item.SubItems[5].Text;
                mtbSDT.Text = item.SubItems[6].Text;
                txtbDiaChi.Text = item.SubItems[7].Text;
                if (item.SubItems[8].Text == "Nam")
                    rdNam.Checked = true;
                else
                    rdNu.Checked = true;
                // Giả sử môn học được lưu trữ dưới dạng chuỗi phân tách bằng dấu phẩy
                string monHocStr = item.SubItems[9].Text;
                var monHoc = monHocStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                clbMonHoc.ClearSelected();
                foreach (var mh in monHoc)
                {
                    for (int i = 0; i < clbMonHoc.Items.Count; i++)
                    {
                        if (clbMonHoc.Items[i].ToString() == mh)
                        {
                            clbMonHoc.SetItemChecked(i, true);
                            break;
                        }
                    }
                }
            }
        }
        private Student TaoSinhVien()
        {
            Student sv = new Student
            {
                MSSV = mtbMSSV.Text,
                HoTenLot = txtbHoTenLot.Text,
                Ten = txtbTen.Text,
                NgaySinh = dtpNgaySinh.Value,
                Lop = cbbLop.Text,
                SoCMND = mtbCMND.Text,
                SDT = mtbSDT.Text,
                DiaChi = txtbDiaChi.Text,
                GioiTinh = rdNam.Checked ? "Nam" : "Nữ",
            };
            foreach (var mh in clbMonHoc.CheckedItems)
            {
                sv.MonHoc.Add(mh.ToString());
            }
            return sv;
        }
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap())
            {
                return;
            }
            var sv = TaoSinhVien();
            qlSinhVien.Them(sv);
            HienThiDanhSach();
            MessageBox.Show("Thêm sinh viên thành công.");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap())
            {
                return;
            }
            var sv = TaoSinhVien();
            qlSinhVien.CapNhat(sv);
            HienThiDanhSach();
            MessageBox.Show("Cập nhật sinh viên thành công.");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (frmTimKiem f = new frmTimKiem())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    List<Student> ketQua = new List<Student>();
                    switch (f.keyTim)
                    {
                        case "MSSV":
                            ketQua = qlSinhVien.TimKiem(f.TuKhoa, "MSSV");
                            break;
                        case "Họ tên":
                            ketQua = qlSinhVien.TimKiem(f.TuKhoa, "Họ tên");
                            break;
                        case "Lớp":
                            ketQua = qlSinhVien.TimKiem(f.TuKhoa, "Lớp");
                            break;
                    }
                    HienthiDanhSachTim(ketQua);
                    if (ketQua.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên.", "Kết quả");
                    }
                }
            }
        }

        private void tsmiThemMon_Click(object sender, EventArgs e)
        {
            using (frmThemMon f = new frmThemMon())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    string mhMoi = f.TenMon;
                    if (!clbMonHoc.Items.Contains(mhMoi))
                    {
                        clbMonHoc.Items.Add(mhMoi);
                    }
                    else
                    {
                        MessageBox.Show("Môn học đã tồn tại.", "Lỗi");
                    }
                }
            }
        }

        private void tsmiXoaMon_Click(object sender, EventArgs e)
        {
            for (int i = clbMonHoc.Items.Count - 1; i >= 0; i--)
            {
                if (clbMonHoc.GetItemChecked(i))
                {
                    clbMonHoc.Items.RemoveAt(i);
                }
            }
        }

        private void tsmiXoaDSSV_Click(object sender, EventArgs e)
        {
            List<string> dssv = new List<string>();
            foreach (ListViewItem item in lvDSSV.CheckedItems)
            {
                dssv.Add(item.SubItems[0].Text);
            }
            if (dssv.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên để xóa.", "Lỗi");
                return;
            }
            qlSinhVien.Xoa(dssv);
            HienThiDanhSach();
        }
    }
}
