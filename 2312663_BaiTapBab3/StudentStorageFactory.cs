using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312663_BaiTapBab3
{
    public static class StudentStorageFactory
    {
        public static IStudentStorage FromPath(string path)
        {
            var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();

            switch (ext)
            {
                case ".txt":
                    return new DocFiletxt();
                case ".json":
                    return new DocFileJson();
                case ".xml":
                    return new DocFileXML();
                default:
                    throw new NotSupportedException(
                        $"Không hỗ trợ định dạng: {ext}");
            }
        }

    }
}
