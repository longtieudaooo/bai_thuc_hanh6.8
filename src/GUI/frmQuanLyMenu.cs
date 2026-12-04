using System;
using System.Drawing;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();
        private int _selectedMaDV = 0;

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void frmQuanLyMenu_Load(object sender, EventArgs e)
        {
            cboLoaiDV.SelectedIndex = 0;
            LoadDanhSachMenu();
        }

        private void LoadDanhSachMenu()
        {
            dgvMenu.DataSource = _menuBUS.GetAllMenuTable();
        }

        private void ClearInput()
        {
            _selectedMaDV = 0;
            txtTenDV.Text = string.Empty;
            cboLoaiDV.SelectedIndex = 0;
            nudDonGia.Value = 10000;
            nudTonKho.Value = 20;
            txtTenDV.Focus();
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null || dgvMenu.CurrentRow.Cells["colMaDV"].Value == null)
                return;

            _selectedMaDV = Convert.ToInt32(dgvMenu.CurrentRow.Cells["colMaDV"].Value);
            txtTenDV.Text = dgvMenu.CurrentRow.Cells["colTenDV"].Value.ToString();
            cboLoaiDV.SelectedItem = dgvMenu.CurrentRow.Cells["colLoaiDV"].Value.ToString();
            nudDonGia.Value = Convert.ToDecimal(dgvMenu.CurrentRow.Cells["colDonGia"].Value);
            nudTonKho.Value = Convert.ToInt32(dgvMenu.CurrentRow.Cells["colTonKho"].Value);
        }

        private void dgvMenu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMenu.Rows[e.RowIndex];
            if (row.Cells["colLoaiDV"].Value == null || row.Cells["colTonKho"].Value == null) return;

            string loaiDV = row.Cells["colLoaiDV"].Value.ToString();
            int tonKho = Convert.ToInt32(row.Cells["colTonKho"].Value);

            if ((loaiDV == "Đồ ăn" || loaiDV == "Đồ uống") && tonKho <= 10)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 224, 224);
                e.CellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                e.CellStyle.Font = new Font(dgvMenu.Font, FontStyle.Bold);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                MenuDichVuDTO item = new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem != null ? cboLoaiDV.SelectedItem.ToString() : "Đồ uống",
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };

                _menuBUS.ThemDichVu(item);
                LoadDanhSachMenu();
                ClearInput();
                MessageBox.Show("Thêm dịch vụ mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedMaDV <= 0)
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ trong bảng để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MenuDichVuDTO item = new MenuDichVuDTO
                {
                    MaDV = _selectedMaDV,
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem != null ? cboLoaiDV.SelectedItem.ToString() : "Đồ uống",
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };

                _menuBUS.CapNhatDichVu(item);
                LoadDanhSachMenu();
                MessageBox.Show("Cập nhật dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaDV <= 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Bạn có chắc muốn xóa dịch vụ '{0}'?", txtTenDV.Text),
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _menuBUS.XoaDichVu(_selectedMaDV);
                LoadDanhSachMenu();
                ClearInput();
                MessageBox.Show("Xóa dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            if (_selectedMaDV <= 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần nhập thêm tồn kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int sl = (int)nudSoLuongNhap.Value;
                _menuBUS.NhapThemTonKho(_selectedMaDV, sl);
                LoadDanhSachMenu();
                MessageBox.Show(string.Format("Đã nhập thêm {0} đơn vị vào kho thành công!", sl),
                    "Nhập kho thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
