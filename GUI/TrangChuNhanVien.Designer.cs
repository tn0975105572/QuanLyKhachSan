namespace GUI_KhachSan
{
    partial class TrangChuNhanVien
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrangChuNhanVien));
            this.panelchinh = new Guna.UI2.WinForms.Guna2Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.videotrangchu = new AxWMPLib.AxWindowsMediaPlayer();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.panelchinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.videotrangchu)).BeginInit();
            this.SuspendLayout();
            // 
            // panelchinh
            // 
            this.panelchinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(200)))));
            this.panelchinh.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelchinh.BackgroundImage")));
            this.panelchinh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelchinh.BorderColor = System.Drawing.Color.White;
            this.panelchinh.BorderRadius = 20;
            this.panelchinh.BorderThickness = 3;
            this.panelchinh.Controls.Add(this.pictureBox1);
            this.panelchinh.Controls.Add(this.label6);
            this.panelchinh.Controls.Add(this.label4);
            this.panelchinh.Controls.Add(this.label2);
            this.panelchinh.Controls.Add(this.label1);
            this.panelchinh.Controls.Add(this.videotrangchu);
            this.panelchinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelchinh.Location = new System.Drawing.Point(0, 0);
            this.panelchinh.Name = "panelchinh";
            this.panelchinh.Size = new System.Drawing.Size(1472, 693);
            this.panelchinh.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(838, 185);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(514, 291);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(712, 117);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(10, 537);
            this.label6.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(723, 505);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(727, 125);
            this.label4.TabIndex = 3;
            this.label4.Text = "Là nơi hội tụ của tinh thần đổi mới, sáng tạo và khát vọng vươn xa, UTEHY chính l" +
    "à hành trình đầy cảm hứng mà mỗi sinh viên đều mong muốn được trải nghiệm và chi" +
    "nh phục.";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Cooper Black", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label2.Location = new System.Drawing.Point(402, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(682, 55);
            this.label2.TabIndex = 1;
            this.label2.Text = "Quản Lý Ký Túc Xá UTEHY";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Orange;
            this.label1.Location = new System.Drawing.Point(548, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(319, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "- Chào mừng bạn đến với -";
            // 
            // videotrangchu
            // 
            this.videotrangchu.Enabled = true;
            this.videotrangchu.Location = new System.Drawing.Point(14, 117);
            this.videotrangchu.Name = "videotrangchu";
            this.videotrangchu.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("videotrangchu.OcxState")));
            this.videotrangchu.Size = new System.Drawing.Size(692, 501);
            this.videotrangchu.TabIndex = 7;
            this.videotrangchu.Enter += new System.EventHandler(this.axWindowsMediaPlayer1_Enter);
            this.videotrangchu.Leave += new System.EventHandler(this.videotrangchu_Leave);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 30;
            this.guna2Elipse1.TargetControl = this;
            // 
            // TrangChuNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelchinh);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "TrangChuNhanVien";
            this.Size = new System.Drawing.Size(1472, 693);
            this.panelchinh.ResumeLayout(false);
            this.panelchinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.videotrangchu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelchinh;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private AxWMPLib.AxWindowsMediaPlayer videotrangchu;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
