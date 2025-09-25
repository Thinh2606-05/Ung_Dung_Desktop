using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace Lab03_BaiTap
{
    public interface DuLieuFile
    {
        List<Student> DocFile(string fileName);
        void LuuFile(string fileName, List<Student> students);
    }

    // 1. Đọc ghi file txt
    public class DocGhiFileTXT : DuLieuFile
    {
        public List<Student> DocFile(string fileName)
        {
            var list = new List<Student>();
            if (!File.Exists(fileName))
                return list;
            foreach (var line in File.ReadAllLines(fileName))
            {
                var parts = line.Split('\t');
                if (parts.Length >= 10)
                {
                    var sv = new Student
                    {
                        MSSV = parts[0],
                        HoTenLot = parts[1],
                        Ten = parts[2],
                        NgaySinh = DateTime.ParseExact(parts[3], "dd/MM/yyyy", null),
                        Lop = parts[4],
                        SoCMND = parts[5],
                        SDT = parts[6],
                        DiaChi = parts[7],
                        GioiTinh = parts[8],
                        MonHoc = new List<string>(parts[9].Split(','))
                    };
                    list.Add(sv);
                }
            }
            return list;
        }
        public void LuuFile(string filename, List<Student> student)
        {
            using (var writer = new StreamWriter(filename))
            {
                foreach (var sv in student)
                {
                    string monHoc = string.Join(",", sv.MonHoc);
                    writer.WriteLine($"{sv.MSSV}\t{sv.HoTenLot}\t{sv.Ten}\t{sv.NgaySinh:dd/MM/yyyy}\t{sv.Lop}\t{sv.SoCMND}\t{sv.SDT}\t{sv.DiaChi}\t{sv.GioiTinh}\t{monHoc}");
                }
            }
        }
    }


    // 2. Đọc ghi file XML
    public class DocGhiFileXML : DuLieuFile
    {
        public List<Student> DocFile(string fileName)
        {
            if(!File.Exists(fileName))
                return new List<Student>();
            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
            using (FileStream fs = new FileStream(fileName, FileMode.Open))
            {
                return (List<Student>)serializer.Deserialize(fs);
            }
        }
        public void LuuFile(string fileName, List<Student> students)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                serializer.Serialize(fs, students);
            }
        }
    }

    // 3. Đọc ghi file JSON
    public class  DocGhiFileJSON : DuLieuFile
    {
        public List<Student> DocFile(string fileName)
        {
            if (!File.Exists(fileName))
                return new List<Student>();
            var json = File.ReadAllText(fileName);
            return JsonConvert.DeserializeObject<List<Student>>(json);
        }
        public void LuuFile(string fileName, List<Student> students)
        {
            string json = JsonConvert.SerializeObject(students, Formatting.Indented);
            File.WriteAllText(fileName, json);
        }
    }
}
