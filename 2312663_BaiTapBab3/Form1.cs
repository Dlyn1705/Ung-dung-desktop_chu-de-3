using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.IO;

namespace _2312663_BaiTapBab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private qlsv qlsv;
        private string filePathmonhoc = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\monhoc.txt"));
        private string filePathds = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\ds.txt"));
        private string _currentPath;
        private IStudentStorage _currentStorage;
        private void LoadMonHoc()
        {
            checkedListBox1.Items.Clear();

            if (File.Exists(filePathmonhoc))
            {
                foreach (var line in File.ReadAllLines(filePathmonhoc))
                {
                    string mon = line.Trim();
                    if (!string.IsNullOrWhiteSpace(mon))
                        checkedListBox1.Items.Add(mon, false); 
                }
            }
        }
        private void ThemSV(Student sv)
        {
            ListViewItem lvitem = new ListViewItem(sv.MSSV);
            lvitem.SubItems.Add(sv.TenLot);
            lvitem.SubItems.Add(sv.Ten);
            lvitem.SubItems.Add(sv.NgaySinh.ToShortDateString());
            string gt = "Nữ";
            if (sv.GioiTinh)
                gt = "Nam";
            lvitem.SubItems.Add(gt);
            lvitem.SubItems.Add(sv.Lop);
            lvitem.SubItems.Add(sv.SoCMND);
            lvitem.SubItems.Add(sv.SoDT);
            lvitem.SubItems.Add(sv.DiaChi);
            string mh = "";
            foreach (string s in sv.MonHocDK)
                mh += s + ",";
            mh = mh.Substring(0, mh.Length - 1);
            lvitem.SubItems.Add(mh);
            this.lvdssv.Items.Add(lvitem);
        }
        private void LoadListView()
        {
            this.lvdssv.Items.Clear();
            foreach (Student sv in qlsv.dssv)
            {
                ThemSV(sv);
            }
        }
        private Student GetStudent()
        {
            Student sv = new Student();
            List<string> mh = new List<string>();
            sv.MSSV = this.mtxtMSSV.Text;
            sv.TenLot = this.txtHoTenLot.Text;
            sv.Ten = this.txtTen.Text;
            sv.NgaySinh = this.dtpNgaySinh.Value;
            bool gioitinh = true;
            if (rdNu.Checked)
                gioitinh = false;
            sv.GioiTinh = gioitinh;
            sv.Lop = this.cboLop.Text;
            sv.SoCMND = this.mtxtSoCMND.Text;
            sv.SoDT = this.mtxtSoDT.Text;
            sv.DiaChi = this.txtDiaChi.Text;
            for (int i = 0; i < this.checkedListBox1.Items.Count; i++)
                if (checkedListBox1.GetItemChecked(i))
                    mh.Add(checkedListBox1.Items[i].ToString());
            sv.MonHocDK = mh;
            return sv;
        }

        private Student GetStudentLV(ListViewItem lvitem)
        {
            Student sv = new Student();
            sv.MSSV = lvitem.SubItems[0].Text;
            sv.TenLot = lvitem.SubItems[1].Text;
            sv.Ten = lvitem.SubItems[2].Text;
            sv.NgaySinh = DateTime.Parse(lvitem.SubItems[3].Text);
            sv.GioiTinh = false;
            if (lvitem.SubItems[4].Text == "Nam")
                sv.GioiTinh = true;
            sv.Lop = lvitem.SubItems[5].Text;
            sv.SoCMND = lvitem.SubItems[6].Text;
            sv.SoDT = lvitem.SubItems[7].Text;
            sv.DiaChi = lvitem.SubItems[8].Text;
            List<string> mh = new List<string>();
            string[] s = lvitem.SubItems[9].Text.Split(',');
            foreach (string t in s)
                mh.Add(t);
            sv.MonHocDK = mh;
            return sv;
        }
        private void ThongTin(Student sv)
        {
            this.mtxtMSSV.Text = sv.MSSV;
            this.txtHoTenLot.Text = sv.TenLot;
            this.txtTen.Text = sv.Ten;
            this.dtpNgaySinh.Value = sv.NgaySinh;
            if (sv.GioiTinh)
                this.rdNam.Checked = true;
            else
                this.rdNam.Checked = true;
            this.cboLop.Text = sv.Lop;
            this.mtxtSoCMND.Text = sv.SoCMND;
            this.mtxtSoDT.Text = sv.SoDT;
            this.txtDiaChi.Text = sv.DiaChi;
            for (int i = 0; i < this.checkedListBox1.Items.Count; i++)
                this.checkedListBox1.SetItemChecked(i, false);
            foreach (string s in sv.MonHocDK)
            {
                for (int i = 0; i < this.checkedListBox1.Items.Count; i++)
                    if (s.CompareTo(this.checkedListBox1.Items[i]) == 0)
                        this.checkedListBox1.SetItemChecked(i, true);
            }
        }

        private void lvdssv_SelectedIndexChanged(object sender, EventArgs e)
        {
            int count = this.lvdssv.SelectedItems.Count;
            if (count > 0)
            {
                ListViewItem lvitem = this.lvdssv.SelectedItems[0];
                Student sv = GetStudentLV(lvitem);
                ThongTin(sv);
            } 
                
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult re = MessageBox.Show("Chắc chắn muốn thoát?", "Thông báo", MessageBoxButtons.YesNo);
            if (re == DialogResult.Yes) 
                Application.Exit();
        }
        private int SoSanhMS(object sv1, object sv2)
        {
            Student sv = sv2 as Student;
            return sv.MSSV.CompareTo(sv1);
        }
        private void MacDinh()
        {
            this.mtxtMSSV.Text = "";
            this.txtHoTenLot.Text = "";
            this.txtTen.Text = "";
            this.dtpNgaySinh.Value = DateTime.Now;
            this.rdNam.Checked = true;
            this.txtDiaChi.Text = "";
            this.mtxtSoCMND.Text = "";
            this.mtxtSoDT.Text = "";
            if (this.cboLop.Items.Count > 0)
                this.cboLop.Text = this.cboLop.Items[0].ToString();
            else
                this.cboLop.Text = "";
            for (int i = 0; i < this.checkedListBox1.Items.Count - 1; i++)
                this.checkedListBox1.SetItemChecked(i, false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTra()) return;
            Student sv = GetStudent();
            if(qlsv.Tim(sv.MSSV, new SoSanh(SoSanhMS))!=null)
            {
                MessageBox.Show("Đã tồn tại mssv", "Thông báo", MessageBoxButtons.OK);
                mtxtMSSV.Focus();
                return;
            }    
            qlsv.Them1(sv);
            if (string.IsNullOrWhiteSpace(_currentPath) || _currentStorage == null)
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "All supported|*.txt;*.json;*.xml|Text|*.txt|JSON|*.json|XML|*.xml";
                    sfd.FileName = "ds.txt";
                    if (sfd.ShowDialog() != DialogResult.OK)
                        return; 
                    _currentPath = sfd.FileName;
                    _currentStorage = StudentStorageFactory.FromPath(_currentPath);
                }
            }
            _currentStorage.Write(_currentPath, qlsv.dssv);
            LoadListView();          
            MessageBox.Show("Đã thêm sinh viên!", "Thông báo");
            this.MacDinh();
        }
        #region KiemTra
        private bool KiemTraGioiTinh()
        {
            if (!rdNam.Checked && !rdNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return false;
            }
            return true;
        }
        private bool KiemTraSL(string text, int doDai)
        {
            return text.Length == doDai && text.All(char.IsDigit);
        }
        private bool KiemTraDinhDang()
        {
            if (!KiemTraSL(mtxtMSSV.Text, 7))
            {
                MessageBox.Show("MSSV phải gồm đúng 7 chữ số!");
                mtxtMSSV.Focus();
                return false;
            }

            if (!KiemTraSL(mtxtSoCMND.Text, 9))
            {
                MessageBox.Show("Số CMND phải gồm đúng 9 chữ số!");
                mtxtSoCMND.Focus();
                return false;
            }

            if (!KiemTraSL(mtxtSoDT.Text, 10))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số!");
                mtxtSoDT.Focus();
                return false;
            }

            return true;
        }


        private bool KiemTraRong()
        {
            if (new[] { mtxtMSSV.Text, txtHoTenLot.Text, txtTen.Text,
                cboLop.Text, mtxtSoCMND.Text, mtxtSoDT.Text, txtDiaChi.Text }
                .Any(string.IsNullOrWhiteSpace) ||
                checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Nhập đầy đủ thông tin và chọn ít nhất một môn!",
                                "Thông báo");
                return false;
            }
            return true;
        }

        private bool KiemTra()
        {
            return KiemTraDinhDang() && KiemTraRong() &&  KiemTraGioiTinh();
        }
        #endregion

        #region thexoamonhoc
        private void ThemmonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string monmoi = Interaction.InputBox("Nhập tên môn học:", "Thêm môn", "").Trim();
            if (string.IsNullOrWhiteSpace(monmoi)) return;

            bool daco = false;
            foreach (object item in checkedListBox1.Items)
            {
                if (string.Equals(item.ToString(), monmoi, StringComparison.OrdinalIgnoreCase))
                {
                    daco = true;
                    break; 
                }
            }

            if (!daco)
                checkedListBox1.Items.Add(monmoi, true);
            else
                MessageBox.Show("Đã có môn học này", "Thông báo", MessageBoxButtons.OK);
            using (StreamWriter sw = new StreamWriter(filePathmonhoc, false)) 
            {
                foreach (var item in checkedListBox1.Items)
                    sw.WriteLine(item.ToString());
            }
        }

        private void XoaMonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Hãy chọn ít nhất một môn để xóa!");
                return;
            }

            foreach (int i in checkedListBox1.CheckedIndices.Cast<int>().OrderByDescending(x => x))
                checkedListBox1.Items.RemoveAt(i);
            using (StreamWriter sw = new StreamWriter(filePathmonhoc, false)) 
            {
                foreach (var item in checkedListBox1.Items)
                    sw.WriteLine(item.ToString());
            }
        }
        #endregion
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!KiemTra()) return;
            Student sv = GetStudent();
            bool kq;
            kq = qlsv.Sua(sv, sv.MSSV, SoSanhMS);
            if(kq)
            {
                qlsv.GhiFile(filePathds);
                MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK);
                this.LoadListView();
                this.LoadMonHoc();
            }
        }

        private void xóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            int count, i;
            ListViewItem lvitem;
            count = this.lvdssv.Items.Count - 1;
            for (i = count; i >= 0; i--)
            {
                lvitem = this.lvdssv.Items[i];
                if (lvitem.Checked)
                {
                    qlsv.Xoa(lvitem.SubItems[0].Text, SoSanhMS);
                    this.lvdssv.Items.RemoveAt(i);
                }
            }
            qlsv.GhiFile(filePathds);
            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK);
            this.MacDinh();
        }

        #region TimKiem
        private IEnumerable<Student> TimTheoMSSV(IEnumerable<Student> source,string mssv)
        {
            return source.Where(s => s.MSSV.Equals(mssv, StringComparison.OrdinalIgnoreCase));
        }

        private IEnumerable<Student> TimTheoTen(IEnumerable<Student> source,string ten)
        {
            return source.Where(s =>
                s.Ten.IndexOf(ten, StringComparison.OrdinalIgnoreCase) >= 0 ||
                ($"{s.Ten}").IndexOf(ten, StringComparison.OrdinalIgnoreCase) >= 0);
        }
        private IEnumerable<Student> TimTheoLop(IEnumerable<Student> source,string lop)
        {
            return source.Where(s => s.Lop.IndexOf(lop, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private List<Student> _tam = null;
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTim.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                LoadListView();
                _tam = null;
                return;
            }
            IEnumerable<Student> source = (cbLoc.Checked && _tam != null)
        ? _tam
        : qlsv.dssv;
            IEnumerable<Student> ketQua;

            if (rdMSSV.Checked)
                ketQua = TimTheoMSSV(source, tuKhoa);
            else if (rdTen.Checked)
                ketQua = TimTheoTen(source, tuKhoa);
            else
                ketQua = TimTheoLop(source, tuKhoa);

            var list = ketQua.ToList();
            if (list.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sinh viên nào phù hợp.");
                return;
            }
            _tam = list;
            LoadLoc(list);
        }
        private void LoadLoc(IEnumerable<Student> source)
        {
            lvdssv.Items.Clear();
            foreach (var sv in source)
            {
                var item = new ListViewItem(sv.MSSV);
                item.SubItems.Add($"{sv.TenLot}");
                item.SubItems.Add($"{sv.Ten}");
                item.SubItems.Add(sv.NgaySinh.ToString("dd/MM/yyyy"));
                item.SubItems.Add(sv.GioiTinh ? "Nam" : "Nữ");
                item.SubItems.Add(sv.Lop);
                item.SubItems.Add(sv.SoCMND);
                item.SubItems.Add(sv.SoDT);
                item.SubItems.Add(sv.DiaChi);
                item.SubItems.Add(string.Join(", ", sv.MonHocDK));
                lvdssv.Items.Add(item);
            }
        }
        #endregion

        private void btnDocfile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "All supported|*.txt;*.json;*.xml|Text|*.txt|JSON|*.json|XML|*.xml";
                ofd.InitialDirectory = Application.StartupPath; 

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string path = ofd.FileName;
                    _currentPath = path;
                    _currentStorage = StudentStorageFactory.FromPath(_currentPath);
                    var list = _currentStorage.Read(path) ?? new List<Student>();
                    qlsv.dssv = list;
                    LoadListView();
                    LoadMonHoc();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            qlsv = new qlsv();
            _currentPath = filePathds;
            _currentStorage=  StudentStorageFactory.FromPath(filePathds);
            var list = _currentStorage.Read(filePathds);
            qlsv.dssv = list;
            LoadListView();
            LoadMonHoc();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.MacDinh();
        }
    }
}
