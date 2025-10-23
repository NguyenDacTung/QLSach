using QLSach.DAL.Entities;
using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace QLSach
{
    public partial class FormLoaiSach : Form
    {
        QLSachDB db = new QLSachDB();

        public FormLoaiSach()
        {
            InitializeComponent();
        }

        private void FormLoaiSach_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var data = db.LoaiSaches
                         .Select(l => new { l.MaLoai, l.TenLoai })
                         .ToList();
            dataGridView1.DataSource = data;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text) || string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            if (!int.TryParse(txtMaLoai.Text.Trim(), out int ma))
            {
                MessageBox.Show("Mã loại phải là số nguyên!");
                return;
            }

            // Kiểm tra trùng mã
            if (db.LoaiSaches.Any(l => l.MaLoai == ma))
            {
                MessageBox.Show("Mã loại đã tồn tại!");
                return;
            }

            // Thêm mới
            LoaiSach loai = new LoaiSach
            {
                MaLoai = ma,
                TenLoai = txtTenLoai.Text.Trim()
            };

            db.LoaiSaches.Add(loai);
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Thêm thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaLoai.Text.Trim(), out int ma))
            {
                MessageBox.Show("Mã loại không hợp lệ!");
                return;
            }

            var loai = db.LoaiSaches.Find(ma);
            if (loai != null)
            {
                loai.TenLoai = txtTenLoai.Text.Trim();
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Sửa thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy loại sách!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaLoai.Text.Trim(), out int ma))
            {
                MessageBox.Show("Mã loại không hợp lệ!");
                return;
            }

            var loai = db.LoaiSaches.Find(ma);
            if (loai != null)
            {
                db.LoaiSaches.Remove(loai);
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Xóa thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy loại sách!");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaLoai.Text = dataGridView1.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = dataGridView1.Rows[e.RowIndex].Cells["TenLoai"].Value.ToString();
            }
        }
    }
}
