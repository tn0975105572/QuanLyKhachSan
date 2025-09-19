using AxWMPLib;
using System;
using System.Windows.Forms;

namespace GUI_KhachSan
{
    public partial class TrangChu : UserControl
    {
        public TrangChu()
        {
            InitializeComponent();
           
        }
        private void videotrangchu_Enter(object sender, EventArgs e)
        {
            string videoPath = "C:\\Users\\tn097\\OneDrive - Zenn Group\\Desktop\\DoAn1_QuanLyKhachSan-master\\IMG\\Trang Chủ\\GIỚI THIỆU TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT HƯNG YÊN 2023.mp4";
            if (System.IO.File.Exists(videoPath))
            {
                videotrangchu.URL = videoPath;
                videotrangchu.settings.autoStart = true;
            }
            else
            {
                MessageBox.Show("Không thể tìm thấy file video.");
            }
        }

       
    }
}
