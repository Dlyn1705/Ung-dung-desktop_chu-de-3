using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2312663_BaiTapBab3
{
    public class DocFiletxt :IStudentStorage
    {
        private const char ColSep = '|';
        private const char ListSep = ';';
        private const string DateFmt = "dd/MM/yyyy";

        public List<Student> Read(string path)
        {
            var list = new List<Student>();
            if (!File.Exists(path)) return list;

            foreach (var raw in File.ReadAllLines(path))
            {
                var line = raw.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

                var p = line.Split(';');
                if (p.Length < 10) continue;

                list.Add(new Student
                {
                    MSSV = p[0].Trim(),
                    TenLot = p[1].Trim(),
                    Ten = p[2].Trim(),
                    NgaySinh = DateTime.ParseExact(p[3].Trim(), DateFmt, CultureInfo.InvariantCulture),
                    GioiTinh = p[4].Trim() == "1",
                    Lop = p[5].Trim(),
                    SoCMND = p[6].Trim(),
                    SoDT = p[7].Trim(),
                    DiaChi = p[8].Trim(),
                    MonHocDK = p[9].Split(new[] { ListSep }, StringSplitOptions.RemoveEmptyEntries)
                                  .Select(s => s.Trim())      
                                  .ToList()
                });
            }
            return list;
        }
        public void Write(string path, List<Student> students)
        {
            var lines = students.Select(s => string.Join(";", new[]
            {
            s.MSSV,
            s.TenLot,
            s.Ten,
            s.NgaySinh.ToString(DateFmt),
            s.GioiTinh ? "1" : "0",
            s.Lop,
            s.SoCMND,
            s.SoDT,
            s.DiaChi,
            string.Join(",", s.MonHocDK ?? new List<string>())
        }));
            File.WriteAllLines(path, lines);
        }
    }
}
