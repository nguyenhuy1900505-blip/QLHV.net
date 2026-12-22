using System;

namespace QLHienvatnet.Models
{
    public class KhoHienVat
    {
        public int MaKho { get; set; }
        public string TenKho { get; set; }
        public string ViTri { get; set; }
        public int SucChua { get; set; }
        public int SoLuongHienTai { get; set; }
        public int SoHienVatThucTe { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; }
        public string TrangThaiDuyet { get; set; }
        public bool TrangThaiXoa { get; set; }
        public DateTime NgayTao { get; set; }
    }
}