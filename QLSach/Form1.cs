using QLSach.DAL.Entities;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QLSach
{
    public partial class Form1 : Form
    {
        private QLSachDB db = new QLSachDB();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadLoaiSach();
            LoadSach();
        }

        // Load loại sách vào combobox
        private void LoadLoaiSach()
        {
            try
            {
                var loaiSachList = db.LoaiSaches.ToList();
                cboLoaiSach.DataSource = loaiSachList;
                cboLoaiSach.DisplayMember = "TenLoai";
                cboLoaiSach.ValueMember = "Maloai";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải loại sách: " + ex.Message);
            }
        }

        // Load sách vào DataGridView
        private void LoadSach()
        {
            try
            {
                var query = from s in db.Saches
                            join l in db.LoaiSaches on s.Maloai equals l.Maloai
                            where s.TenSach.Contains(txtLoctenSach.Text) ||
                                  s.MaSach.Contains(txtLoctenSach.Text) ||
                                  s.NamXB.ToString().Contains(txtLoctenSach.Text)
                            select new
                            {
                                s.MaSach,
                                s.TenSach,
                                s.NamXB,
                                TenLoai = l.TenLoai
                            };

                dgvsach.Rows.Clear();

                foreach (var sach in query.ToList())
                {
                    int rowIndex = dgvsach.Rows.Add();
                    dgvsach.Rows[rowIndex].Cells["ColumMaSach"].Value = sach.MaSach;
                    dgvsach.Rows[rowIndex].Cells["ColumnTenSach"].Value = sach.TenSach;
                    dgvsach.Rows[rowIndex].Cells["ColumnNamXB"].Value = sach.NamXB;
                    dgvsach.Rows[rowIndex].Cells["ColumnTheLoai"].Value = sach.TenLoai;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu sách: " + ex.Message);
            }
        }

        // Lọc sách
        private void txtLoctenSach_TextChanged(object sender, EventArgs e)
        {
            LoadSach();
        }

        // Khi chọn dòng trong DataGridView
        private void dgvsach_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvsach.SelectedRows.Count > 0 && dgvsach.SelectedRows[0].Cells["ColumMaSach"].Value != null)
            {
                DataGridViewRow row = dgvsach.SelectedRows[0];
                txtMaSach.Text = row.Cells["ColumMaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["ColumnTenSach"].Value.ToString();
                txtNamXB.Text = row.Cells["ColumnNamXB"].Value.ToString();

                // Tìm và chọn đúng loại sách
                string tenLoai = row.Cells["ColumnTheLoai"].Value.ToString();
                var loaiSach = db.LoaiSaches.FirstOrDefault(l => l.TenLoai == tenLoai);
                if (loaiSach != null)
                {
                    cboLoaiSach.SelectedValue = loaiSach.Maloai;
                }
            }
        }

        // Thêm sách mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Kiểm tra mã sách đã tồn tại chưa
                if (db.Saches.Any(s => s.MaSach == txtMaSach.Text.Trim()))
                {
                    MessageBox.Show("Mã sách đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var sach = new Sach
                {
                    MaSach = txtMaSach.Text.Trim().ToUpper(),
                    TenSach = txtTenSach.Text.Trim(),
                    NamXB = int.Parse(txtNamXB.Text.Trim()),
                    Maloai = (int)cboLoaiSach.SelectedValue
                };

                db.Saches.Add(sach);
                db.SaveChanges();

                MessageBox.Show("Thêm mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSach();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sửa thông tin sách
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                var sach = db.Saches.Find(txtMaSach.Text.Trim());
                if (sach != null)
                {
                    sach.TenSach = txtTenSach.Text.Trim();
                    sach.NamXB = int.Parse(txtNamXB.Text.Trim());
                    sach.Maloai = (int)cboLoaiSach.SelectedValue;

                    db.SaveChanges();
                    MessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSach();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Sách cần sửa không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa sách
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var sach = db.Saches.Find(txtMaSach.Text.Trim());
                if (sach != null)
                {
                    if (MessageBox.Show("Bạn có muốn xóa không?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        db.Saches.Remove(sach);
                        db.SaveChanges();
                        MessageBox.Show("Xóa sách thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSach();
                        ClearFields();
                    }
                }
                else
                {
                    MessageBox.Show("Sách cần xóa không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Validate dữ liệu nhập
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
                string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                string.IsNullOrWhiteSpace(txtNamXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMaSach.Text.Trim().Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSach.Focus();
                return false;
            }

            if (!int.TryParse(txtNamXB.Text.Trim(), out int namXB))
            {
                MessageBox.Show("Năm xuất bản phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNamXB.Focus();
                return false;
            }

            return true;
        }

        // Xóa các trường nhập liệu
        private void ClearFields()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            if (cboLoaiSach.Items.Count > 0)
                cboLoaiSach.SelectedIndex = 0;
        }

        private void thốngKêSáchTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLoaiSach f = new FormLoaiSach();
            f.ShowDialog();
        }
    }
}
