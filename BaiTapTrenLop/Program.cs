using System;
using System.Collections.Generic;
using System.Linq;

namespace BaiTapSinhVien
{
    public class SinhVien
    {
        public string HoTen { get; set; }
        public int Tuoi { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public bool LaNamCuoi { get; set; }
        public SinhVien(string hoTen, int tuoi, string khoa, double diemTB, bool laNamCuoi)
        {
            HoTen = hoTen;
            Tuoi = tuoi;
            Khoa = khoa;
            DiemTB = diemTB;
            LaNamCuoi = laNamCuoi;
        }
        public void HienThi()
        {
            Console.WriteLine($"- {HoTen,-15} | Tuổi: {Tuoi} | Khoa: {Khoa,-15} | Điểm TB: {DiemTB:F1} | Năm cuối: {(LaNamCuoi ? "Có" : "Không")}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 
            List<SinhVien> danhSachSV = new List<SinhVien>
            {
                new SinhVien("Nguyễn Văn A", 20, "Công nghệ số", 8.5, false),
                new SinhVien("Lê Thị B", 22, "Kinh tế", 7.2, true),
                new SinhVien("Trần Văn C", 19, "Công nghệ số", 9.1, false),
                new SinhVien("Phạm Thị D", 23, "Ngoại ngữ", 8.8, true),
                new SinhVien("Hoàng Văn E", 18, "Công nghệ số", 6.5, false),
                new SinhVien("Vũ Thị F", 21, "Kinh tế", 9.5, false)
            };
            Console.WriteLine("=== DANH SÁCH TẤT CẢ SINH VIÊN ===");
            foreach (var sv in danhSachSV) sv.HienThi();
            Console.WriteLine("\n==================================\n");
            // 1. Tìm sinh viên max tuổi và min tuổi
            var svMaxTuoi = danhSachSV.OrderByDescending(s => s.Tuoi).FirstOrDefault();
            var svMinTuoi = danhSachSV.OrderBy(s => s.Tuoi).FirstOrDefault();
            Console.WriteLine("YÊU CẦU 1: Max/Min tuổi");
            Console.WriteLine($"+ Sinh viên Max tuổi: {svMaxTuoi?.HoTen} ({svMaxTuoi?.Tuoi} tuổi)");
            Console.WriteLine($"+ Sinh viên Min tuổi: {svMinTuoi?.HoTen} ({svMinTuoi?.Tuoi} tuổi)\n");
            // 2. Kiểm tra có sinh viên thuộc khoa Công nghệ số hay không
            bool coSVCongNgheSo = danhSachSV.Any(s => s.Khoa == "Công nghệ số");
            Console.WriteLine("YÊU CẦU 2: Kiểm tra khoa");
            Console.WriteLine($"+ Có sinh viên khoa 'Công nghệ số' không? -> {(coSVCongNgheSo ? "Có" : "Không")}\n");
            // 3. Lấy 1 sinh viên có điểm TB cao nhất khoa (Ví dụ: khoa Công nghệ số)
            string tenKhoaCanTim = "Công nghệ số";
            var svXuatSacNhatKhoa = danhSachSV
                .Where(s => s.Khoa == tenKhoaCanTim)
                .OrderByDescending(s => s.DiemTB)
                .FirstOrDefault();
            Console.WriteLine($"YÊU CẦU 3: Sinh viên điểm TB cao nhất khoa '{tenKhoaCanTim}'");
            if (svXuatSacNhatKhoa != null)
                Console.WriteLine($"+ Đó là: {svXuatSacNhatKhoa.HoTen} (Điểm: {svXuatSacNhatKhoa.DiemTB})\n");
            else
                Console.WriteLine($"+ Không có sinh viên nào thuộc khoa này.\n");
            // 4. Bỏ qua các sinh viên năm cuối, hiển thị danh sách còn lại
            var dsKhongPhaiNamCuoi = danhSachSV.Where(s => !s.LaNamCuoi).ToList();
            Console.WriteLine("YÊU CẦU 4: Danh sách sinh viên (Bỏ qua năm cuối)");
            foreach (var sv in dsKhongPhaiNamCuoi)
            {
                sv.HienThi();
            }
            Console.ReadLine();
            // Phạm Ngọc Phi- 2415053122229- 225LTC#01
        }
    }
}