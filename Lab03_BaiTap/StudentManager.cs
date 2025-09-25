using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_BaiTap
{
    public class StudentManager
    {
        private List<Student> students;
        private DuLieuFile dulieu;
        private string filename;

        public StudentManager(DuLieuFile dulieu, string filename)
        {
            this.dulieu = dulieu;
            this.filename = filename;
            students = dulieu.DocFile(filename);
        }
        private string TaoMSSV(string lop)
        {
            string khoa = lop.Substring(lop.Length - 2); // Lấy 2 số cuối lớp
            string AA = khoa;
            string BB = "10";

            // Tìm số CCC lớn nhất hiện có
            int maxCCC = 0;
            foreach (var sv in students)
            {
                if (sv.MSSV.StartsWith(AA + BB))
                {
                    int ccc = int.Parse(sv.MSSV.Substring(4));
                    if (ccc > maxCCC)
                        maxCCC = ccc;
                }
            }
            string CCC = (maxCCC + 1).ToString("D3"); // luôn đủ 3 số
            return AA + BB + CCC;
        }
        public List<Student> LayAllSinhVien()
        {
            return students;
        }
        public void Them(Student sv)
        {
            // Sinh MSSV theo lớp
            sv.MSSV = TaoMSSV(sv.Lop);
            if (students.Any(s => s.MSSV == sv.MSSV))
                MessageBox.Show("MSSV đã tồn tại.");
            students.Add(sv);
            Luu();
        }
        public void CapNhat(Student sv)
        {
            var cu = students.FirstOrDefault(s => s.MSSV == sv.MSSV);
            if (cu != null)
            {
                students.Remove(cu);
                students.Add(sv);
                Luu();
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên để cập nhật.", "Lỗi");
            }
        }
        public void Xoa(List<string> dssv)
        {
            students.RemoveAll(s => dssv.Contains(s.MSSV));
            Luu();
        }
        public List<Student> TimKiem(string key, string type)
        {
            key = key.ToLower();
            return students.Where(s =>
            {
                if (type == "MSSV")
                    return s.MSSV.Contains(key);
                else if (type == "Họ tên")
                    return (s.HoTenLot + " " + s.Ten).ToLower().Contains(key);
                else if (type == "Lớp")
                    return s.Lop.ToLower().Contains(key);
                else if (type == "Số CMND")
                    return s.SoCMND.ToLower().Contains(key);
                else if (type == "SĐT")
                    return s.SDT.ToLower().Contains(key);
                else if (type == "Địa chỉ")
                    return s.DiaChi.ToLower().Contains(key);
                else if (type == "Môn học")
                    return s.MonHoc.Any(mh => mh.ToLower().Contains(key));
                return false;
            }).ToList();
        }
        private void Luu()
        {
            dulieu.LuuFile(filename, students);
        }
        public List<Student> TimKiem(string mssv = "", string ten = "", string lop = "")
        {
            return students.Where(s =>
                (string.IsNullOrEmpty(mssv) || s.MSSV.Contains(mssv)) &&
                (string.IsNullOrEmpty(ten) || (s.HoTenLot + " " + s.Ten).Contains(ten)) &&
                (string.IsNullOrEmpty(lop) || s.Lop.Contains(lop))
            ).ToList();
        }
    }
}
