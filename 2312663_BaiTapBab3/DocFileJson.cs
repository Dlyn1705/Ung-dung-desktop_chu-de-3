using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace _2312663_BaiTapBab3
{
    internal class DocFileJson :IStudentStorage
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Culture = new CultureInfo("vi-VN"),     
            DateFormatString = "dd/MM/yyyy",        
            DateParseHandling = DateParseHandling.DateTime,
            NullValueHandling = NullValueHandling.Ignore,
            Formatting = Formatting.Indented
        };

        public List<Student> Read(string path)
        {
            if (!File.Exists(path)) return new List<Student>();
            var json = File.ReadAllText(path, Encoding.UTF8);
            var list = JsonConvert.DeserializeObject<List<Student>>(json, Settings);
            return list ?? new List<Student>();
        }

        public void Write(string path, List<Student> students)
        {
            var json = JsonConvert.SerializeObject(students ?? new List<Student>(), Settings);
            File.WriteAllText(path, json, Encoding.UTF8);
        }
    }
}
