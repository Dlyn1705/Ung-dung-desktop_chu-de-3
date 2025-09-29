using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace _2312663_BaiTapBab3
{
    public delegate int SoSanh(object sv1, object sv2);
    //private IStudentStorage docfile = new IStudentStorage();
    class qlsv
    {

        public List<Student> dssv;
        public qlsv() { dssv = new List<Student>(); }
        public Student this[int i]
        {
            get { return this.dssv[i]; }
            set { dssv[i] = value; }
        }
        

        public void Them1(Student sv)
        {
            this.dssv.Add(sv);
        }
        public Student Tim(object obj, SoSanh ss)
        {
            Student svrs = null;
            foreach (Student sv in dssv)
            {
                if(ss(obj,sv)==0)
                { svrs = sv; break; }
            }
            return svrs;
        }
        public bool Sua(Student suasv,object obj, SoSanh ss)
        {
            int i, count;
            bool kq = false;
            count = this.dssv.Count;
            for(i=0;i<count;i++)
            {
                if (ss(obj, this[i])==0)
                {
                    this[i] = suasv;
                    kq = true;
                    break;
                }
            }
            return kq;
        }
        public void Xoa(object obj, SoSanh ss)
        {
            int i = dssv.Count - 1;
            for(;i>=0;i--) 
                if(ss(obj, this[i])==0)
                    this.dssv.RemoveAt(i);
        }
        public void DocFile(string path)
        {
            string t;
            string[] s;
            Student sv;
            using (StreamReader sr = new StreamReader(path, Encoding.UTF8))
            {
                while((t=sr.ReadLine())!=null)
                {
                    s = t.Split(';');
                    sv = new Student();
                    sv.MSSV = s[0];
                    sv.TenLot = s[1];
                    sv.Ten = s[2];
                    sv.NgaySinh = DateTime.ParseExact(s[3], "dd/MM/yyyy", null);
                    sv.GioiTinh = false;
                    if (s[4] == "1")
                        sv.GioiTinh = true;
                    sv.Lop = s[5];
                    sv.SoCMND = s[6];
                    sv.SoDT = s[7];
                    sv.DiaChi = s[8];
                    string[] monhoc = s[9].Split(',');
                    foreach(string mh in monhoc)
                        sv.MonHocDK.Add(mh);
                    this.Them1(sv);
                }
            }
        }

        public void GhiFile(string path)
        {
            
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Đường dẫn không hợp lệ.");

            string ext = Path.GetExtension(path).ToLowerInvariant();
            switch (ext)
            {
                case ".json":
                    var json = new DocFileJson();
                    json.Write(path, dssv);
                    break;
                case ".xml":
                    var xml = new DocFileXML();
                    xml.Write(path, dssv);
                    break;
                case ".txt":
                default:
                    var txt=new DocFiletxt();
                    txt.Write(path, dssv);
                    break;
            }
        }
        private void GhiText(string path, List<Student> dssv)
        {
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            using (StreamWriter sw = new StreamWriter(new FileStream(path, FileMode.Create),
                                                      Encoding.UTF8))
            {
                foreach (Student sv in dssv)
                {
                    string gt = sv.GioiTinh ? "1" : "0"; // 1 = Nam, 0 = Nữ
                    string mh = string.Join(",", sv.MonHocDK ?? new List<string>());
                    string line = string.Format(vi,
                        "{0};{1};{2};{3};{4};{5};{6};{7};{8};{9}",
                        sv.MSSV, sv.TenLot, sv.Ten,
                        sv.NgaySinh.ToString("dd/MM/yyyy", vi),
                        gt, sv.Lop, sv.SoCMND, sv.SoDT, sv.DiaChi, mh);
                    sw.WriteLine(line);
                }
            }
        }

        private void GhiJson(string path, List<Student> dssv)
        {
            var settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented    // thụt đầu dòng đẹp
            };

            // Ghi trực tiếp ra file text UTF8
            var json = JsonConvert.SerializeObject(dssv ?? new List<Student>(), settings);
            File.WriteAllText(path, json, Encoding.UTF8);
        }

        private void GhiXml(string path, List<Student> dssv)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                serializer.Serialize(fs, dssv);
            }
        }

    }
}

