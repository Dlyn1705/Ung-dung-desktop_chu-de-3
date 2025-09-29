using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;

namespace _2312663_BaiTapBab3
{
    [XmlRoot("Students")]
    public class StudentList
    {
        [XmlElement("Student")]
        public List<Student> Items { get; set; } = new List<Student>();
    }
    internal class DocFileXML: IStudentStorage
    {
        public  List<Student> Read(string path)
        {
            var ser = new XmlSerializer(typeof(List<Student>));
            using (var fs = File.OpenRead(path))
                return (List<Student>)ser.Deserialize(fs) ?? new List<Student>();
        }


        public void Write(string path, List<Student> students)
        {
            var ser = new XmlSerializer(typeof(List<Student>));
            using (var fs = File.Create(path))
                ser.Serialize(fs, students ?? new List<Student>());
        }
    }
}
