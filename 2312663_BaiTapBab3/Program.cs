using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312663_BaiTapBab3
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
            Console.Write("Nhập đường dẫn file (txt/json/xml): ");
            string path = Console.ReadLine();

            IStudentStorage storage = StudentStorageFactory.FromPath(path);
            List<Student> list = storage.Read(path);

            foreach (var s in list)
            {
                Console.WriteLine($"{s.MSSV,-8} {s.TenLot} {s.Ten} {s.Lop}");
            }
        }
    }
}
