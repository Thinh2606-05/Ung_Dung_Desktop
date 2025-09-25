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
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace Lab03_ThaoTacTapTin
{
    public partial class frmChinh : Form
    {
        public frmChinh()
        {
            InitializeComponent();
        }

        // 1. Đọc và tạo tập tin dạng văn bản
        private void WriteReadText(string filename, string[] text)
        {
            // Ghi dữ liệu text vào filename
            File.WriteAllLines(filename, text);
            // Đọc dữ liệu từ filename hiển thị ra màn hình
            foreach (string s in File.ReadAllLines(filename))
            {
                Console.WriteLine(s);
            }
            Console.ReadLine();
        }


        // 2. Đọc tập tin JSON bằng Visual Studio
        private void btnReadJSON_Click(object sender, EventArgs e)
        {
            string Str = "";
            string Path = @"D:\\Phát triển ứng dụng desktop\\Lab03\\Lab03_ThaoTacTapTin\\Lab03_ThaoTacTapTin\\bin\\Debug\\students.json";
            List<StudentInfo> List = LoadJSON(Path);
            for (int i = 0; i < List.Count; i++)
            {
                StudentInfo info = List[i];
                Str += string.Format("Sinh viên {0} có MSSV: {1}, họ tên: {2}, " +
                    " điểm TB: {3}\r\n", i + 1, info.MSSV, info.HoTen, info.Diem);
            }
            MessageBox.Show(Str);
        }
        /// <summary>
        /// Phương thức đọc tập tin JSON
        /// </summary>
        /// <param name="Path">Đường dẫn tới tập tin</param>
        /// <returns>Danh sách các đối tượng từ tập tin JSON</returns>
        private List<StudentInfo> LoadJSON(string Path)
        {
            // Khai báo danh sách lưu trữ
            List<StudentInfo> List = new List<StudentInfo>();
            // Đối tượng đọc tập tin
            StreamReader r = new StreamReader(Path);
            string json = r.ReadToEnd(); // Đọc toàn bộ tập tin
            var array = (JObject)JsonConvert.DeserializeObject(json);
            // Lấy đối tượng sinhvien
            var students = array["sinhvien"].Children();
            foreach (var item in students)
            {
                // Lấy các thành phần
                string mssv = item["MSSV"].Value<string>();
                string hoten = item["hoten"].Value<string>();
                int tuoi = item["tuoi"].Value<int>();
                double diem = item["diem"].Value<double>();
                bool tongiao = item["tongiao"].Value<bool>();
                // Chuyển vào đối tượng StudentInfo
                StudentInfo info = new StudentInfo(mssv, hoten, tuoi, diem, tongiao);
                List.Add(info); // Thêm vào danh sách
            }
            return List; // Trả về danh sách
        }
    }
}
