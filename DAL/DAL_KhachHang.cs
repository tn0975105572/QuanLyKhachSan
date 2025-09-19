using DTO_KhachSan;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_KhachSan
{
    public class DAL_SinhVien 
    {
        DAL_KetNoi kn = new DAL_KetNoi();
        private static SqlCommand cmd;
        private static SqlDataAdapter da;
        private static DataTable dt;
        public DataTable DuLieuSinhVien ()
        {
            dt = new DataTable();
            kn.moketnoi();
            string thucthi = "Select * from SinhVien ";
            da = new SqlDataAdapter(thucthi, DAL_KetNoi.sqlcon);
            da.Fill(dt);
            return dt;
        }
        public bool KTCMND(DTO_SinhVien  kh)
        {
            bool kt = false;
            try
            {
                kn.moketnoi();
                string thucthi = "SELECT COUNT(*) FROM SinhVien  WHERE CMND_SinhVien  = @CMND_SinhVien ";
                int count;
                using (cmd = new SqlCommand(thucthi, DAL_KetNoi.sqlcon))
                {
                    cmd.Parameters.AddWithValue("@CMND_SinhVien ", kh.CMND_SinhVien );
                    count = (int)cmd.ExecuteScalar();
                }
                kt = count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra thông tin khách hàng: " + ex.Message);
            }
            finally
            {
                kn.dongketnoi();
            }
            return kt;
        }
        public void ADD(DTO_SinhVien  kh)
        {
            try
            {
                kn.moketnoi();
                string thucthi = "Insert into SinhVien (Ten_SinhVien ,Tuoi_SinhVien ,CMND_SinhVien ,GioiTinh_SinhVien ,Email_SinhVien ,SDT_SinhVien ,DiaChi_SinhVien ) Values (@Ten_SinhVien ,@Tuoi_SinhVien ,@CMND_SinhVien ,@GioiTinh_SinhVien ,@Email_SinhVien ,@SDT_SinhVien ,@DiaChi_SinhVien ) ";
                using (cmd = new SqlCommand(thucthi, DAL_KetNoi.sqlcon))
                {
                    cmd.Parameters.AddWithValue("@Ten_SinhVien ", kh.Ten_SinhVien );
                    cmd.Parameters.AddWithValue("@Tuoi_SinhVien ", kh.Tuoi_SinhVien );
                    cmd.Parameters.AddWithValue("@CMND_SinhVien ", kh.CMND_SinhVien );
                    cmd.Parameters.AddWithValue("@GioiTinh_SinhVien ", kh.GioiTinh_SinhVien );
                    cmd.Parameters.AddWithValue("@Email_SinhVien ", kh.Email_SinhVien );
                    cmd.Parameters.AddWithValue("@SDT_SinhVien ", kh.SDT_SinhVien );
                    cmd.Parameters.AddWithValue("@DiaChi_SinhVien ", kh.DiaChi_SinhVien );
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm sinh viên: " + ex.Message);
            }
            finally { kn.dongketnoi(); }
        }
        public void Update(DTO_SinhVien  kh)
        {
            try
            {
                kn.moketnoi();
                string thucthi = "UPDATE SinhVien  SET Ten_SinhVien =@Ten_SinhVien ,Tuoi_SinhVien =@Tuoi_SinhVien ,CMND_SinhVien =@CMND_SinhVien ,GioiTinh_SinhVien =@GioiTinh_SinhVien ,Email_SinhVien =@Email_SinhVien ,SDT_SinhVien =@SDT_SinhVien ,DiaChi_SinhVien =@DiaChi_SinhVien  WHERE ID_SinhVien  = @ID_SinhVien  ";
                using (cmd = new SqlCommand(thucthi, DAL_KetNoi.sqlcon))
                {
                    cmd.Parameters.AddWithValue("@ID_SinhVien ", kh.ID_SinhVien );
                    cmd.Parameters.AddWithValue("@Ten_SinhVien ", kh.Ten_SinhVien );
                    cmd.Parameters.AddWithValue("@Tuoi_SinhVien ", kh.Tuoi_SinhVien );
                    cmd.Parameters.AddWithValue("@CMND_SinhVien ", kh.CMND_SinhVien );
                    cmd.Parameters.AddWithValue("@GioiTinh_SinhVien ", kh.GioiTinh_SinhVien );
                    cmd.Parameters.AddWithValue("@Email_SinhVien ", kh.Email_SinhVien );
                    cmd.Parameters.AddWithValue("@SDT_SinhVien ", kh.SDT_SinhVien );
                    cmd.Parameters.AddWithValue("@DiaChi_SinhVien ", kh.DiaChi_SinhVien );
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sửa thông tin khách hàng: " + ex.Message);
            }
            finally { kn.dongketnoi(); }
        }
        public void Delete(DTO_SinhVien  kh)
        {
            try
            {
                kn.moketnoi();
                using (cmd = new SqlCommand("DeleteSinhVien ", DAL_KetNoi.sqlcon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID_SinhVien ", kh.ID_SinhVien );
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa tài khoản và nhân viên: " + ex.Message);
            }
        }
        public DataTable TimKiem(string search, DTO_SinhVien  kh)
        {
            dt = new DataTable();
            kn.moketnoi();
            string thucthi = "SELECT * FROM SinhVien  WHERE 1=1";
            if (!string.IsNullOrEmpty(search))
                thucthi += " AND Ten_SinhVien  LIKE '%' + @Search + '%'";
            if (kh != null)
            {
                if (kh.ID_SinhVien  > 0)
                    thucthi += " AND ID_SinhVien  = @ID_SinhVien ";
                if (!string.IsNullOrEmpty(kh.Ten_SinhVien ))
                    thucthi += " AND Ten_SinhVien  LIKE '%' + @Ten_SinhVien  + '%'";
                if (kh.Tuoi_SinhVien  >0)
                    thucthi += " AND Tuoi_SinhVien  = @Tuoi_SinhVien  ";
                if (!string.IsNullOrEmpty(kh.CMND_SinhVien ))
                    thucthi += " AND CMND_SinhVien  = @CMND_SinhVien  ";
                if (!string.IsNullOrEmpty(kh.GioiTinh_SinhVien ))
                    thucthi += " AND GioiTinh_SinhVien  = @GioiTinh_SinhVien ";
                if (!string.IsNullOrEmpty(kh.Email_SinhVien ))
                    thucthi += " AND Email_SinhVien  LIKE '%' + @Email_SinhVien  + '%'";
                if (!string.IsNullOrEmpty(kh.SDT_SinhVien ))
                    thucthi += " AND SDT_SinhVien  = @SDT_SinhVien ";
                if (!string.IsNullOrEmpty(kh.DiaChi_SinhVien ))
                    thucthi += " AND DiaChi_SinhVien  LIKE '%' + @DiaChi_SinhVien  + '%'";
            }
            cmd = new SqlCommand(thucthi, DAL_KetNoi.sqlcon);
            cmd.Parameters.AddWithValue("@Search", search);
            if (kh != null)
            {
                cmd.Parameters.AddWithValue("@ID_SinhVien ", kh.ID_SinhVien );
                cmd.Parameters.AddWithValue("@Ten_SinhVien ", kh.Ten_SinhVien );
                cmd.Parameters.AddWithValue("@Tuoi_SinhVien ", kh.Tuoi_SinhVien );
                cmd.Parameters.AddWithValue("@CMND_SinhVien ", kh.CMND_SinhVien );
                cmd.Parameters.AddWithValue("@GioiTinh_SinhVien ", kh.GioiTinh_SinhVien );
                cmd.Parameters.AddWithValue("@Email_SinhVien ", kh.Email_SinhVien );
                cmd.Parameters.AddWithValue("@SDT_SinhVien ", kh.SDT_SinhVien );
                cmd.Parameters.AddWithValue("@DiaChi_SinhVien ", kh.DiaChi_SinhVien );
            }
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
    }
}
