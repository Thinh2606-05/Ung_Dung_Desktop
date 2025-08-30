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
    public partial class FormChinh : Form
    {
        public FormChinh()
        {
            InitializeComponent();
        }

        private void tsmiBai1_Click(object sender, EventArgs e)
        {
            var form  = new FormBai1();
            form.ShowDialog();
        }

        private void tsmiBai2_Click(object sender, EventArgs e)
        {
            var form= new FormBai2();
            form.ShowDialog();
        }

        private void tsmiBai3_Click(object sender, EventArgs e)
        {
            var form = new FormBai3();
            form.ShowDialog();
        }

        private void bai4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormBai4();
            form.ShowDialog();
        }

        private void bai5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormBai5();

            form.ShowDialog();
        }

        private void bai6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormBai6();

            form.ShowDialog();

        }

        private void bai7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormBai7();

            form.ShowDialog();
        }
    }
}
