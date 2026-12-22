using System;

namespace QLHienvatnet.Models
{
    public class HienVat
    {
        public int MaHienVat { get; set; }
        public string SoHieu { get; set; }
        public string TenHienVat { get; set; }
        public int? MaLoai { get; set; }
        public string TenLoai { get; set; }
        public int? MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int? MaKho { get; set; }
        public string TenKho { get; set; }
        public int? MaNguoiGiao { get; set; }
        public string TenNguoiGiao { get; set; }
        public string NienDai { get; set; }
        public string XuatXu { get; set; }
        public string ChatLieu { get; set; }
        public string KichThuoc { get; set; }
        public string TrongLuong { get; set; }
        public decimal GiaTriUocTinh { get; set; }
        public string TrangThai { get; set; }
        public string MoTa { get; set; }
        public string NguoiTao { get; set; }
        public DateTime? NgayTao { get; set; }
    }
}