using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHienvatnet.Models
{
    public class NguoiDung
    {
        public int MaTaiKhoan { get; set; }

        public int? MaNhanVien { get; set; }

        public string TenDangNhap { get; set; }

        public string HoTen { get; set; }

        public string VaiTro { get; set; }

        /// <summary>Chức vụ của nhân viên, dùng để tải quyền tuỳ biến (PhanQuyenChucVu).</summary>
        public string ChucVu { get; set; }

        public NguoiDung()
        {
            TenDangNhap = "";
            HoTen = "";
            VaiTro = "";
            ChucVu = "";
        }
    }

    public static class PhienDangNhap
    {
        public static NguoiDung NguoiDungHienTai { get; set; }

        public static bool DaDangNhap
        {
            get { return NguoiDungHienTai != null; }
        }

        public static void DangXuat()
        {
            NguoiDungHienTai = null;
        }
    }
}
