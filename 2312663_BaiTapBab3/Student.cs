using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312663_BaiTapBab3
{
    public class Student   {
        public string MSSV {  get; set; }
        public string TenLot { get; set; }
        public string Ten {  get; set; }
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string Lop { get; set; }
        public string SoCMND {  get; set; }
        public string SoDT {  get; set; }
        public string DiaChi { get; set; }
        public List<string> MonHocDK {  get; set; }
        public Student()
        {
            MonHocDK = new List<string>();
        }
        public Student(string mssv, string tenlot, string ten, DateTime ngaysinh, bool gioitinh,
            string lop, string socmnd,string sdt, string diachi, List<string>monhoc)
        {
            MSSV = mssv;
            TenLot = tenlot;
            Ten = ten;
            NgaySinh = ngaysinh;
            GioiTinh = gioitinh;
            Lop = lop;
            SoCMND = socmnd;
            SoDT = sdt;
            DiaChi = diachi;
            MonHocDK = monhoc;
        }
        public string GetThongTin()
        {
            string monHoc = string.Join(", ", MonHocDK);
            return $"MSSV: {MSSV}, Họ và tên: {TenLot} {Ten}, Ngày sinh: {NgaySinh.ToShortDateString()}, " +
                   $"Giới tính: {GioiTinh}, Lớp: {Lop}, CMND: {SoCMND}, SĐT: {SoDT}, " +
                   $"Địa chỉ: {DiaChi}, Môn học: {monHoc}";
        }
        //public StudentInfo(string mssv,)
    }
}
