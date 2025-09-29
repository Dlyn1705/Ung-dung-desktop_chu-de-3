using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312663_BaiTapBab3
{
    public interface IStudentStorage
    {
        List<Student> Read(string path);
        void Write(string path, List<Student> students);
    }
}
