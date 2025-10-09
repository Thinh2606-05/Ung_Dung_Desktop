using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312757_NguyenNgocBaoThinh
{
    public interface DuLieuFile
    {
        List<NhaCungCap> DocFile(string fileName);
        void LuuFile(string fileName, List<NhaCungCap> nhaCungCap);
    }

    // 1. Đọc ghi file txt
    public class DocGhiFileTXT : DuLieuFile
    {
        public List<NhaCungCap> DocFile(string fileName)
        {
            var list = new List<NhaCungCap>();
            if (!File.Exists(fileName))
                return list;
            foreach (var line in File.ReadAllLines(fileName))
            {
                var parts = line.Split(',');
                if (parts.Length == 5)
                {
                    var ncc = new NhaCungCap
                    {
                        MaNhaCungCap = parts[0],
                        TenNhaCungCap = parts[1],
                        DiaChi = parts[2],

                        SoDienThoai = parts[3],
                        MoTa = parts[4],

                    };
                    list.Add(ncc);
                }
            }
            return list;
        }
        public void LuuFile(string filename, List<NhaCungCap> nhaCungCap)
        {
            using (var writer = new StreamWriter(filename))
            {
                foreach (var ncc in nhaCungCap)
                {

                    writer.WriteLine($"{ncc.MaNhaCungCap},{ncc.TenNhaCungCap},{ncc.DiaChi},{ncc.SoDienThoai},{ncc.MoTa}");
                }
            }
        }
    }
}
