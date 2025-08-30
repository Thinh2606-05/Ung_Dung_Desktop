using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThietKeForm
{
    public partial class FormBai4 : Form
    {
        public FormBai4()
        {
            InitializeComponent();
        }
        List<string> list = new List<string>();
        private void txtSoCanTim_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnTimSo_Click(object sender, EventArgs e)
        {
           int  soCanTim =int.Parse( txtSoCanTim.Text);
            lblKetQua.Text = "Không Tìm Thấy";
            foreach (int so in listBox1.Items)
            {
                if (so == soCanTim)
                {
                    lblKetQua.Text = "Tìm Thấy";
                    break;
                }
            }
            
         
                
        }

        private void FormBai4_Load(object sender, EventArgs e)
        {
            Random  rand = new Random();
            int so;
            for (int i = 0; i <= 10; i++)
            {
                so = rand.Next(1, 100);
                listBox1.Items.Add(so);
            }
        }
    }
}
