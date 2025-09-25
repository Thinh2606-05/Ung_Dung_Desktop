using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lab03_BaiTap
{
    [XmlRoot("Students")]
    public class Student
    {
        public string MSSV { get; set; }
        public string HoTenLot { get; set; }
        public string Ten { get; set; }
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; }
        public string SoCMND { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public string GioiTinh { get; set; }
        public List<string> MonHoc { get; set; }

        public Student()
        {
            MonHoc = new List<string>();
        }
        public override string ToString()
        {
            return $"{MSSV} - {HoTenLot} {Ten}";
        }
    }
}
