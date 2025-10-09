using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312757_NguyenNgocBaoThinh
{
    public class QuanLyNhaCungCap
    {
        private List<NhaCungCap> nhaCungCap;
        private DuLieuFile dulieu;
        private string filename;
        public QuanLyNhaCungCap(DuLieuFile dulieu, string filename)
        {
            this.dulieu = dulieu;
            this.filename = filename;
            nhaCungCap = dulieu.DocFile(filename);
        }
        public List<NhaCungCap> LayAllNhaCungCap()
        {
            return nhaCungCap;  
        }
        
    }
}
