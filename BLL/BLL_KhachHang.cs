using DAL_KhachSan;
using DTO_KhachSan;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_KhachSan
{
    public class BLL_SinhVien
    {
        DAL_SinhVien dalkh = new DAL_SinhVien();
        public DataTable HienThiSinhVien()
        {
            return dalkh.DuLieuSinhVien();
        }
        public bool KTCMND(DTO_SinhVien kh)
        {
            return dalkh.KTCMND(kh);
        }
        public void ADD(DTO_SinhVien kh)
        {
            try
            {
                dalkh.ADD(kh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm Khách Hàng " + ex.Message);
            }
        }

        public void Update(DTO_SinhVien kh)
        {
            try
            {
                dalkh.Update(kh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật thông tin Khách Hàng: " + ex.Message);
            }
        }
        public void Delete(DTO_SinhVien kh)
        {
            try
            {
                dalkh.Delete(kh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa thông tin khách hàng: " + ex.Message);
            }
        }
        public DataTable TimKiemSinhVien(string search, DTO_SinhVien kh)
        {
            try
            {
                return dalkh.TimKiem(search, kh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm thông tin khách hàng: " + ex.Message);
            }
        }
    }
}
