using BLL_KhachSan;
using DTO_KhachSan;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_KhachSan
{
    public partial class GUI_CaiDat : Form
    {
        public GUI_CaiDat()
        {
            InitializeComponent();
            txtpass.UseSystemPasswordChar = true;
        }
        DTO_TaiKhoan tk = new DTO_TaiKhoan();
        DTO_NhanVien nv = new DTO_NhanVien();
        BLL_CaiDat bllcd = new BLL_CaiDat();
        private void panelchucnang_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            GUI_TrangChuNhanVien trangChunv = new GUI_TrangChuNhanVien();
            this.Hide();
            trangChunv.ShowDialog();
        }

        private void btnminimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Bạn chắc chắn muốn đóng", "Thông Báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (check == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void btnresettk_Click(object sender, EventArgs e)
        {
            foreach (Control c in panelchucnangtk.Controls)
            {
                if (c is Guna2TextBox)
                {
                    (c as Guna2TextBox).Text = "";
                }
                txtcheckemail.Text = "";
            }
        }

        private void chkhien_CheckedChanged(object sender, EventArgs e)
        {
            if (chkhien.Checked)
            {
                txtpass.UseSystemPasswordChar = false;
            }
            else
            {
                txtpass.UseSystemPasswordChar = true;
            }
        }

        private void txtcheckcmnd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtsodienthoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtidtaikhoan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtidnhanvien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void HienThiTaiKhoan()
        {
            tk.Email_TaiKhoan = txtcheckemail.Text;
            
        }
        private void HienThiNhanVien()
        {
            nv.CMND_NhanVien = txtcheckcmnd.Text;
           
        }
        private void btnemail_Click(object sender, EventArgs e)
        {
            tk.Email_TaiKhoan = txtcheckemail.Text.Trim();

            DataTable dt = bllcd.HienEmail(tk);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtidtaikhoan.Text = row["ID_TaiKhoan"].ToString();
                txtemailtk.Text = row["Email_TaiKhoan"].ToString();
                txtpass.Text = row["Pass_TaiKhoan"].ToString();
                txtvaitrotk.Text = row["Role_TaiKhoan"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản với email đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btncmnd_Click(object sender, EventArgs e)
        {
            nv.CMND_NhanVien = txtcheckcmnd.Text.Trim();

            DataTable dt = bllcd.HienCMND(nv);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtidnhanvien.Text = row["ID_NhanVien"].ToString();
                txttennhanvien.Text = row["Ten_NhanVien"].ToString();
                txtcmnd.Text = row["CMND_NhanVien"].ToString();
                cbogioitinh.SelectedItem = row["GioiTinh_NhanVien"].ToString();
                txtsodienthoai.Text = row["SDT_NhanVien"].ToString();
                txtemail.Text = row["Email_NhanVien"].ToString();
                txtdiachi.Text = row["DiaChi_NhanVien"].ToString();
                txtchucvu.Text = row["Role_NhanVien"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên với số CMND đã nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


       
       

        private void btncapnhattk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtidtaikhoan.Text) || string.IsNullOrEmpty(txtpass.Text) || string.IsNullOrEmpty(txtemailtk.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tk.ID_TaiKhoan = int.Parse(txtidtaikhoan.Text);
            tk.Pass_TaiKhoan = txtpass.Text;
            tk.Email_TaiKhoan = txtemailtk.Text;
            try
            {
                bllcd.CapNhatTaiKhoan(tk);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"cập nhật thất bại. Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnresetnv_Click(object sender, EventArgs e)
        {
            foreach (Control c in panelchucnangnv.Controls)
            {
                if (c is Guna2TextBox)
                {
                    (c as Guna2TextBox).Text = "";
                }
                txtcheckcmnd.Text = "";
            }
        }

        private void btncapnhatnv_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtidnhanvien.Text) || string.IsNullOrEmpty(txttennhanvien.Text) || string.IsNullOrEmpty(txtcmnd.Text) || string.IsNullOrEmpty(cbogioitinh.Text) || string.IsNullOrEmpty(txtsodienthoai.Text) || string.IsNullOrEmpty(txtemail.Text) || string.IsNullOrEmpty(txtdiachi.Text) || string.IsNullOrEmpty(txtchucvu.Text))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            nv.ID_NhanVien = int.Parse(txtidnhanvien.Text);
            nv.Ten_NhanVien = txttennhanvien.Text;
            nv.CMND_NhanVien = txtcmnd.Text;
            nv.GioiTinh_NhanVien = cbogioitinh.Text;
            nv.SDT_NhanVien = txtsodienthoai.Text;
            nv.Email_NhanVien = txtemailtk.Text;
            nv.DiaChi_NhanVien = txtdiachi.Text;
            nv.Role_NhanVien = txtchucvu.Text;
            if (nv.SDT_NhanVien.Length < 10 || nv.SDT_NhanVien.Length > 10)
            {
                MessageBox.Show("Vui lòng nhập số điện thoại đúng yêu cầu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!nv.SDT_NhanVien.StartsWith("0"))
            {
                MessageBox.Show("Số điện thoại bắt đầu từ số 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bllcd.CapNhatNhanVien(nv);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HienThiNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"cập nhật thất bại. Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtcheckemail_Leave(object sender, EventArgs e)
        {
            if (txtcheckemail.Text == "")
            {
                txtcheckemail.Text = "Nhập Email Tài Khoản";
            }
        }

        private void txtcheckemail_Enter(object sender, EventArgs e)
        {
            if (txtcheckemail.Text == "Nhập Email Tài Khoản")
            {
                txtcheckemail.Text = "";
            }
        }

        private void txtcheckcmnd_Leave(object sender, EventArgs e)
        {
            if (txtcheckcmnd.Text == "")
            {
                txtcheckcmnd.Text = "Nhập Số CMND";
            }
        }

        private void txtcheckcmnd_Enter(object sender, EventArgs e)
        {
            if (txtcheckcmnd.Text == "Nhập Số CMND")
            {
                txtcheckcmnd.Text = "";
            }
        }
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;
        private void panelchinh_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void panelchinh_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtcheckcmnd_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

