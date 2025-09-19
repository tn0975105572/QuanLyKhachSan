namespace GUI_KhachSan
{
    partial class GUI_TrangChuAdmin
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUI_TrangChuAdmin));
            this.panelchinh = new Guna.UI2.WinForms.Guna2Panel();
            this.btnminimize = new Guna.UI2.WinForms.Guna2Button();
            this.btnclose = new Guna.UI2.WinForms.Guna2Button();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.paneldulieu = new Guna.UI2.WinForms.Guna2Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.labeltieude = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new Guna.UI2.WinForms.Guna2TextBox();
            this.trangChu1 = new GUI_KhachSan.TrangChu();
            this.panelchucnang = new Guna.UI2.WinForms.Guna2Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnthongke = new Guna.UI2.WinForms.Guna2Button();
            this.btnchuyen = new Guna.UI2.WinForms.Guna2Button();
            this.btntrogiup = new Guna.UI2.WinForms.Guna2Button();
            this.btnthoat = new Guna.UI2.WinForms.Guna2Button();
            this.btnTaiKhoan = new Guna.UI2.WinForms.Guna2Button();
            this.btnnhanvien = new Guna.UI2.WinForms.Guna2Button();
            this.btndichvu = new Guna.UI2.WinForms.Guna2Button();
            this.btnPhong = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelchinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.paneldulieu.SuspendLayout();
            this.panelchucnang.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelchinh
            // 
            this.panelchinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(200)))));
            this.panelchinh.BorderColor = System.Drawing.Color.Cyan;
            this.panelchinh.BorderRadius = 20;
            this.panelchinh.BorderThickness = 2;
            this.panelchinh.Controls.Add(this.btnminimize);
            this.panelchinh.Controls.Add(this.btnclose);
            this.panelchinh.Controls.Add(this.guna2CirclePictureBox1);
            this.panelchinh.Controls.Add(this.paneldulieu);
            this.panelchinh.Controls.Add(this.panelchucnang);
            this.panelchinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelchinh.Location = new System.Drawing.Point(0, 0);
            this.panelchinh.Name = "panelchinh";
            this.panelchinh.Size = new System.Drawing.Size(1498, 811);
            this.panelchinh.TabIndex = 42;
            this.panelchinh.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelchinh_MouseDown);
            // 
            // btnminimize
            // 
            this.btnminimize.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnminimize.BackgroundImage")));
            this.btnminimize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnminimize.BorderColor = System.Drawing.Color.Transparent;
            this.btnminimize.BorderRadius = 10;
            this.btnminimize.BorderThickness = 2;
            this.btnminimize.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnminimize.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnminimize.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnminimize.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnminimize.FillColor = System.Drawing.Color.Transparent;
            this.btnminimize.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnminimize.ForeColor = System.Drawing.Color.White;
            this.btnminimize.Location = new System.Drawing.Point(1406, 3);
            this.btnminimize.Name = "btnminimize";
            this.btnminimize.Size = new System.Drawing.Size(37, 31);
            this.btnminimize.TabIndex = 7;
            this.btnminimize.Click += new System.EventHandler(this.btnminimize_Click);
            // 
            // btnclose
            // 
            this.btnclose.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnclose.BackgroundImage")));
            this.btnclose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnclose.BorderColor = System.Drawing.Color.Transparent;
            this.btnclose.BorderRadius = 10;
            this.btnclose.BorderThickness = 2;
            this.btnclose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnclose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnclose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnclose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnclose.FillColor = System.Drawing.Color.Transparent;
            this.btnclose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnclose.ForeColor = System.Drawing.Color.White;
            this.btnclose.Location = new System.Drawing.Point(1449, 3);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(37, 31);
            this.btnclose.TabIndex = 1;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(200)))));
            this.guna2CirclePictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.Image")));
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(1372, 35);
            this.guna2CirclePictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(81, 87);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2CirclePictureBox1.TabIndex = 9;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // paneldulieu
            // 
            this.paneldulieu.BorderColor = System.Drawing.Color.Gold;
            this.paneldulieu.BorderRadius = 20;
            this.paneldulieu.BorderThickness = 2;
            this.paneldulieu.Controls.Add(this.label5);
            this.paneldulieu.Controls.Add(this.labeltieude);
            this.paneldulieu.Controls.Add(this.label4);
            this.paneldulieu.Controls.Add(this.txtTenDangNhap);
            this.paneldulieu.Controls.Add(this.trangChu1);
            this.paneldulieu.Location = new System.Drawing.Point(14, 105);
            this.paneldulieu.Name = "paneldulieu";
            this.paneldulieu.Size = new System.Drawing.Size(1472, 693);
            this.paneldulieu.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(691, 31);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 17);
            this.label5.TabIndex = 72;
            this.label5.Text = "label5";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // labeltieude
            // 
            this.labeltieude.AutoSize = true;
            this.labeltieude.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeltieude.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labeltieude.Location = new System.Drawing.Point(715, 0);
            this.labeltieude.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labeltieude.Name = "labeltieude";
            this.labeltieude.Size = new System.Drawing.Size(117, 36);
            this.labeltieude.TabIndex = 71;
            this.labeltieude.Text = "HOME";
            this.labeltieude.Click += new System.EventHandler(this.labeltieude_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(200)))));
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(1336, 50);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 17);
            this.label4.TabIndex = 11;
            this.label4.Text = "World of Possibilities";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BorderColor = System.Drawing.Color.Gold;
            this.txtTenDangNhap.BorderRadius = 10;
            this.txtTenDangNhap.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTenDangNhap.DefaultText = "";
            this.txtTenDangNhap.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTenDangNhap.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTenDangNhap.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTenDangNhap.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTenDangNhap.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(200)))));
            this.txtTenDangNhap.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTenDangNhap.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenDangNhap.ForeColor = System.Drawing.Color.White;
            this.txtTenDangNhap.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTenDangNhap.Location = new System.Drawing.Point(1339, 21);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.PasswordChar = '\0';
            this.txtTenDangNhap.PlaceholderText = "";
            this.txtTenDangNhap.ReadOnly = true;
            this.txtTenDangNhap.SelectedText = "";
            this.txtTenDangNhap.Size = new System.Drawing.Size(130, 25);
            this.txtTenDangNhap.TabIndex = 8;
            this.txtTenDangNhap.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // trangChu1
            // 
            this.trangChu1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trangChu1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trangChu1.Location = new System.Drawing.Point(0, 0);
            this.trangChu1.Margin = new System.Windows.Forms.Padding(4);
            this.trangChu1.Name = "trangChu1";
            this.trangChu1.Size = new System.Drawing.Size(1472, 693);
            this.trangChu1.TabIndex = 0;
            // 
            // panelchucnang
            // 
            this.panelchucnang.BorderColor = System.Drawing.Color.Gold;
            this.panelchucnang.BorderRadius = 15;
            this.panelchucnang.BorderThickness = 2;
            this.panelchucnang.Controls.Add(this.groupBox1);
            this.panelchucnang.Controls.Add(this.btnthongke);
            this.panelchucnang.Controls.Add(this.btnchuyen);
            this.panelchucnang.Controls.Add(this.btntrogiup);
            this.panelchucnang.Controls.Add(this.btnthoat);
            this.panelchucnang.Controls.Add(this.btnTaiKhoan);
            this.panelchucnang.Controls.Add(this.btnnhanvien);
            this.panelchucnang.Controls.Add(this.btndichvu);
            this.panelchucnang.Controls.Add(this.btnPhong);
            this.panelchucnang.Location = new System.Drawing.Point(12, 12);
            this.panelchucnang.Name = "panelchucnang";
            this.panelchucnang.Size = new System.Drawing.Size(1355, 78);
            this.panelchucnang.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.DarkCyan;
            this.groupBox1.Location = new System.Drawing.Point(1348, 76);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(110, 63);
            this.groupBox1.TabIndex = 83;
            this.groupBox1.TabStop = false;
            // 
            // btnthongke
            // 
            this.btnthongke.BackColor = System.Drawing.Color.Transparent;
            this.btnthongke.BorderColor = System.Drawing.Color.White;
            this.btnthongke.BorderRadius = 10;
            this.btnthongke.BorderThickness = 3;
            this.btnthongke.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnthongke.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnthongke.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnthongke.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnthongke.FillColor = System.Drawing.Color.Transparent;
            this.btnthongke.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnthongke.ForeColor = System.Drawing.Color.Gold;
            this.btnthongke.Image = ((System.Drawing.Image)(resources.GetObject("btnthongke.Image")));
            this.btnthongke.ImageSize = new System.Drawing.Size(30, 30);
            this.btnthongke.Location = new System.Drawing.Point(679, 23);
            this.btnthongke.Name = "btnthongke";
            this.btnthongke.Size = new System.Drawing.Size(155, 41);
            this.btnthongke.TabIndex = 3;
            this.btnthongke.Text = "Thống Kê";
            this.btnthongke.Click += new System.EventHandler(this.btnthongke_Click);
            // 
            // btnchuyen
            // 
            this.btnchuyen.BorderColor = System.Drawing.Color.White;
            this.btnchuyen.BorderRadius = 10;
            this.btnchuyen.BorderThickness = 3;
            this.btnchuyen.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnchuyen.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnchuyen.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnchuyen.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnchuyen.FillColor = System.Drawing.Color.Transparent;
            this.btnchuyen.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnchuyen.ForeColor = System.Drawing.Color.Gold;
            this.btnchuyen.Image = ((System.Drawing.Image)(resources.GetObject("btnchuyen.Image")));
            this.btnchuyen.ImageSize = new System.Drawing.Size(30, 30);
            this.btnchuyen.Location = new System.Drawing.Point(1005, 23);
            this.btnchuyen.Name = "btnchuyen";
            this.btnchuyen.Size = new System.Drawing.Size(257, 41);
            this.btnchuyen.TabIndex = 2;
            this.btnchuyen.Text = "Chế Độ Nhân Viên";
            this.btnchuyen.Click += new System.EventHandler(this.btnchuyen_Click);
            // 
            // btntrogiup
            // 
            this.btntrogiup.BackColor = System.Drawing.Color.Transparent;
            this.btntrogiup.BorderColor = System.Drawing.Color.White;
            this.btntrogiup.BorderRadius = 10;
            this.btntrogiup.BorderThickness = 3;
            this.btntrogiup.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btntrogiup.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btntrogiup.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btntrogiup.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btntrogiup.FillColor = System.Drawing.Color.Transparent;
            this.btntrogiup.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold);
            this.btntrogiup.ForeColor = System.Drawing.Color.Gold;
            this.btntrogiup.Image = ((System.Drawing.Image)(resources.GetObject("btntrogiup.Image")));
            this.btntrogiup.ImageSize = new System.Drawing.Size(30, 30);
            this.btntrogiup.Location = new System.Drawing.Point(840, 23);
            this.btntrogiup.Name = "btntrogiup";
            this.btntrogiup.Size = new System.Drawing.Size(159, 41);
            this.btntrogiup.TabIndex = 0;
            this.btntrogiup.Text = "Trợ Giúp";
            this.btntrogiup.Click += new System.EventHandler(this.btntrogiup_Click);
            // 
            // btnthoat
            // 
            this.btnthoat.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnthoat.BackgroundImage")));
            this.btnthoat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnthoat.BorderColor = System.Drawing.Color.Gold;
            this.btnthoat.BorderRadius = 10;
            this.btnthoat.BorderThickness = 2;
            this.btnthoat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnthoat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnthoat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnthoat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnthoat.FillColor = System.Drawing.Color.Transparent;
            this.btnthoat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnthoat.ForeColor = System.Drawing.Color.White;
            this.btnthoat.Location = new System.Drawing.Point(1268, 23);
            this.btnthoat.Name = "btnthoat";
            this.btnthoat.Size = new System.Drawing.Size(72, 40);
            this.btnthoat.TabIndex = 0;
            this.btnthoat.Click += new System.EventHandler(this.btnthoat_Click);
            // 
            // btnTaiKhoan
            // 
            this.btnTaiKhoan.BackColor = System.Drawing.Color.Transparent;
            this.btnTaiKhoan.BorderColor = System.Drawing.Color.White;
            this.btnTaiKhoan.BorderRadius = 10;
            this.btnTaiKhoan.BorderThickness = 3;
            this.btnTaiKhoan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTaiKhoan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTaiKhoan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTaiKhoan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTaiKhoan.FillColor = System.Drawing.Color.Transparent;
            this.btnTaiKhoan.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnTaiKhoan.ForeColor = System.Drawing.Color.Gold;
            this.btnTaiKhoan.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiKhoan.Image")));
            this.btnTaiKhoan.ImageSize = new System.Drawing.Size(30, 30);
            this.btnTaiKhoan.Location = new System.Drawing.Point(504, 23);
            this.btnTaiKhoan.Name = "btnTaiKhoan";
            this.btnTaiKhoan.Size = new System.Drawing.Size(169, 41);
            this.btnTaiKhoan.TabIndex = 0;
            this.btnTaiKhoan.Text = "Tài Khoản";
            this.btnTaiKhoan.Click += new System.EventHandler(this.btnTaiKhoan_Click);
            // 
            // btnnhanvien
            // 
            this.btnnhanvien.BackColor = System.Drawing.Color.Transparent;
            this.btnnhanvien.BorderColor = System.Drawing.Color.White;
            this.btnnhanvien.BorderRadius = 10;
            this.btnnhanvien.BorderThickness = 3;
            this.btnnhanvien.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnnhanvien.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnnhanvien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnnhanvien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnnhanvien.FillColor = System.Drawing.Color.Transparent;
            this.btnnhanvien.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnhanvien.ForeColor = System.Drawing.Color.Gold;
            this.btnnhanvien.Image = ((System.Drawing.Image)(resources.GetObject("btnnhanvien.Image")));
            this.btnnhanvien.ImageSize = new System.Drawing.Size(30, 30);
            this.btnnhanvien.Location = new System.Drawing.Point(337, 23);
            this.btnnhanvien.Name = "btnnhanvien";
            this.btnnhanvien.Size = new System.Drawing.Size(156, 41);
            this.btnnhanvien.TabIndex = 0;
            this.btnnhanvien.Text = "Nhân Viên";
            this.btnnhanvien.Click += new System.EventHandler(this.btnnhanvien_Click);
            // 
            // btndichvu
            // 
            this.btndichvu.BackColor = System.Drawing.Color.Transparent;
            this.btndichvu.BorderColor = System.Drawing.Color.White;
            this.btndichvu.BorderRadius = 10;
            this.btndichvu.BorderThickness = 3;
            this.btndichvu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btndichvu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btndichvu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btndichvu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btndichvu.FillColor = System.Drawing.Color.Transparent;
            this.btndichvu.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndichvu.ForeColor = System.Drawing.Color.Gold;
            this.btndichvu.Image = ((System.Drawing.Image)(resources.GetObject("btndichvu.Image")));
            this.btndichvu.ImageSize = new System.Drawing.Size(30, 30);
            this.btndichvu.Location = new System.Drawing.Point(172, 23);
            this.btndichvu.Name = "btndichvu";
            this.btndichvu.Size = new System.Drawing.Size(159, 41);
            this.btndichvu.TabIndex = 0;
            this.btndichvu.Text = "Dịch Vụ";
            this.btndichvu.Click += new System.EventHandler(this.btndichvu_Click);
            // 
            // btnPhong
            // 
            this.btnPhong.BackColor = System.Drawing.Color.Transparent;
            this.btnPhong.BorderColor = System.Drawing.Color.White;
            this.btnPhong.BorderRadius = 10;
            this.btnPhong.BorderThickness = 3;
            this.btnPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPhong.FillColor = System.Drawing.Color.Transparent;
            this.btnPhong.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold);
            this.btnPhong.ForeColor = System.Drawing.Color.Gold;
            this.btnPhong.Image = ((System.Drawing.Image)(resources.GetObject("btnPhong.Image")));
            this.btnPhong.ImageSize = new System.Drawing.Size(30, 30);
            this.btnPhong.Location = new System.Drawing.Point(16, 23);
            this.btnPhong.Name = "btnPhong";
            this.btnPhong.Size = new System.Drawing.Size(150, 41);
            this.btnPhong.TabIndex = 0;
            this.btnPhong.Text = "Phòng";
            this.btnPhong.Click += new System.EventHandler(this.btnPhong_Click);
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 30;
            this.guna2Elipse1.TargetControl = this;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // GUI_TrangChuAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1498, 811);
            this.Controls.Add(this.panelchinh);
            this.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "GUI_TrangChuAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GUI_TrangChuAdmin";
            this.Load += new System.EventHandler(this.GUI_TrangChuAdmin_Load);
            this.panelchinh.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.paneldulieu.ResumeLayout(false);
            this.paneldulieu.PerformLayout();
            this.panelchucnang.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelchinh;
        private Guna.UI2.WinForms.Guna2Button btnthoat;
        private Guna.UI2.WinForms.Guna2Panel paneldulieu;
        private Guna.UI2.WinForms.Guna2Panel panelchucnang;
        private Guna.UI2.WinForms.Guna2Button btntrogiup;
        private Guna.UI2.WinForms.Guna2Button btnTaiKhoan;
        private Guna.UI2.WinForms.Guna2Button btnnhanvien;
        private Guna.UI2.WinForms.Guna2Button btndichvu;
        private Guna.UI2.WinForms.Guna2Button btnPhong;
        private TrangChu trangChu1;
        private Guna.UI2.WinForms.Guna2Button btnclose;
        private Guna.UI2.WinForms.Guna2Button btnminimize;
        private Guna.UI2.WinForms.Guna2Button btnchuyen;
        private Guna.UI2.WinForms.Guna2Button btnthongke;
        private Guna.UI2.WinForms.Guna2TextBox txtTenDangNhap;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labeltieude;
        private System.Windows.Forms.Timer timer1;
    }
}