namespace Lab03_BaiTap
{
    partial class frmTimKiem
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.rdSearchLop = new System.Windows.Forms.RadioButton();
            this.rdSearchTen = new System.Windows.Forms.RadioButton();
            this.rdSearchMSSV = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnHuy);
            this.groupBox1.Controls.Add(this.btnTim);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtSearch);
            this.groupBox1.Controls.Add(this.rdSearchLop);
            this.groupBox1.Controls.Add(this.rdSearchTen);
            this.groupBox1.Controls.Add(this.rdSearchMSSV);
            this.groupBox1.Location = new System.Drawing.Point(27, 29);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(509, 154);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tìm kiếm sinh viên";
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(306, 96);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(87, 35);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(154, 96);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(92, 35);
            this.btnTim.TabIndex = 3;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tìm kiếm";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(97, 68);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(373, 22);
            this.txtSearch.TabIndex = 1;
            // 
            // rdSearchLop
            // 
            this.rdSearchLop.AutoSize = true;
            this.rdSearchLop.Location = new System.Drawing.Point(368, 31);
            this.rdSearchLop.Name = "rdSearchLop";
            this.rdSearchLop.Size = new System.Drawing.Size(102, 20);
            this.rdSearchLop.TabIndex = 0;
            this.rdSearchLop.Text = "Tìm theo lớp";
            this.rdSearchLop.UseVisualStyleBackColor = true;
            // 
            // rdSearchTen
            // 
            this.rdSearchTen.AutoSize = true;
            this.rdSearchTen.Location = new System.Drawing.Point(197, 31);
            this.rdSearchTen.Name = "rdSearchTen";
            this.rdSearchTen.Size = new System.Drawing.Size(101, 20);
            this.rdSearchTen.TabIndex = 0;
            this.rdSearchTen.Text = "Tìm theo tên";
            this.rdSearchTen.UseVisualStyleBackColor = true;
            // 
            // rdSearchMSSV
            // 
            this.rdSearchMSSV.AutoSize = true;
            this.rdSearchMSSV.Checked = true;
            this.rdSearchMSSV.Location = new System.Drawing.Point(33, 31);
            this.rdSearchMSSV.Name = "rdSearchMSSV";
            this.rdSearchMSSV.Size = new System.Drawing.Size(120, 20);
            this.rdSearchMSSV.TabIndex = 0;
            this.rdSearchMSSV.TabStop = true;
            this.rdSearchMSSV.Text = "Tìm theo mã số";
            this.rdSearchMSSV.UseVisualStyleBackColor = true;
            // 
            // frmTimKiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(575, 219);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmTimKiem";
            this.Text = "frmTimKiem";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.RadioButton rdSearchLop;
        private System.Windows.Forms.RadioButton rdSearchTen;
        private System.Windows.Forms.RadioButton rdSearchMSSV;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnHuy;
    }
}