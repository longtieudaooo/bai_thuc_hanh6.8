using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BilliardsClub.BUS;

namespace BilliardsClub.GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _thongKeBUS = new ThongKeBUS();
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();
        private DataTable _dtCanhBaoTonKho = null;

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void frmStatistics_Load(object sender, EventArgs e)
        {
            dtpDenNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-6);

            cboLoaiBan.Items.Clear();
            cboLoaiBan.Items.Add("Tất cả");
            List<string> loaiBanList = _banBUS.GetAllLoaiBan();
            foreach (string loai in loaiBanList)
            {
                cboLoaiBan.Items.Add(loai);
            }
            cboLoaiBan.SelectedIndex = 0;

            LoadAllStatistics();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadAllStatistics();
        }

        private void LoadAllStatistics()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;
                string loaiBan = cboLoaiBan.SelectedItem != null ? cboLoaiBan.SelectedItem.ToString() : "Tất cả";

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Lỗi bộ lọc",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadKpiCards(tuNgay, denNgay, loaiBan);
                LoadChartDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
                LoadChartTyTrongLoaiBan(tuNgay, denNgay, loaiBan);
                LoadGridHieuSuatBan(tuNgay, denNgay, loaiBan);
                LoadChartTop5DichVu(tuNgay, denNgay, loaiBan);
                LoadChartKhungGio(tuNgay, denNgay, loaiBan);
                LoadGridCanhBaoTonKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKpiCards(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = _thongKeBUS.GetTongQuanKPI(tuNgay, denNgay, loaiBan);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                decimal tongDoanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                decimal doanhThuGio = Convert.ToDecimal(row["DoanhThuGio"]);
                decimal doanhThuDV = Convert.ToDecimal(row["DoanhThuDichVu"]);
                int tongLuot = Convert.ToInt32(row["TongLuotKhach"]);

                lblKpiTongDoanhThuValue.Text = string.Format("{0:N0} VNĐ", tongDoanhThu);
                lblKpiDoanhThuGioValue.Text = string.Format("{0:N0} VNĐ", doanhThuGio);
                lblKpiDoanhThuDVValue.Text = string.Format("{0:N0} VNĐ", doanhThuDV);
                lblKpiLuotKhachValue.Text = string.Format("{0:N0} hóa đơn", tongLuot);
            }
        }

        /// <summary>
        /// Biểu đồ 1: StackedColumn - Doanh thu theo từng ngày (Tiền giờ chơi vs Tiền dịch vụ)
        /// </summary>
        private void LoadChartDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = _thongKeBUS.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);

            chartDoanhThuNgay.Series.Clear();
            chartDoanhThuNgay.ChartAreas.Clear();
            chartDoanhThuNgay.Legends.Clear();
            chartDoanhThuNgay.Titles.Clear();

            Title title = new Title("DOANH THU THEO NGÀY (TIỀN GIỜ CHƠI VS TIỀN DỊCH VỤ)",
                Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Color.FromArgb(15, 23, 42));
            chartDoanhThuNgay.Titles.Add(title);

            ChartArea area = new ChartArea("AreaDoanhThu");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.LabelStyle.Format = "#,##0";
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisY.Title = "VNĐ";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            chartDoanhThuNgay.ChartAreas.Add(area);

            Legend legend = new Legend("LegendDT");
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;
            legend.Font = new Font("Segoe UI", 8.8F);
            chartDoanhThuNgay.Legends.Add(legend);

            Series sGio = new Series("Tiền giờ chơi")
            {
                ChartType = SeriesChartType.StackedColumn,
                Color = Color.FromArgb(37, 99, 235),
                IsValueShownAsLabel = false
            };
            sGio["PointWidth"] = "0.55";

            Series sDV = new Series("Tiền dịch vụ")
            {
                ChartType = SeriesChartType.StackedColumn,
                Color = Color.FromArgb(16, 185, 129),
                IsValueShownAsLabel = false
            };
            sDV["PointWidth"] = "0.55";

            foreach (DataRow row in dt.Rows)
            {
                string ngayLabel = Convert.ToDateTime(row["Ngay"]).ToString("dd/MM");
                decimal tienGio = Convert.ToDecimal(row["TienGioChoi"]);
                decimal tienDV = Convert.ToDecimal(row["TienDichVu"]);

                int idx1 = sGio.Points.AddXY(ngayLabel, tienGio);
                sGio.Points[idx1].ToolTip = string.Format("{0} - Tiền giờ: {1:N0} đ", ngayLabel, tienGio);

                int idx2 = sDV.Points.AddXY(ngayLabel, tienDV);
                sDV.Points[idx2].ToolTip = string.Format("{0} - Tiền DV: {1:N0} đ", ngayLabel, tienDV);
            }

            chartDoanhThuNgay.Series.Add(sGio);
            chartDoanhThuNgay.Series.Add(sDV);
        }

        /// <summary>
        /// Biểu đồ 2: Pie - Tỷ trọng doanh thu theo Loại bàn (Pool, Carom, Snooker)
        /// </summary>
        private void LoadChartTyTrongLoaiBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = _thongKeBUS.GetDoanhThuTheoLoaiBan(tuNgay, denNgay, loaiBan);

            chartLoaiBan.Series.Clear();
            chartLoaiBan.ChartAreas.Clear();
            chartLoaiBan.Legends.Clear();
            chartLoaiBan.Titles.Clear();

            Title title = new Title("TỶ TRỌNG DOANH THU THEO LOẠI BÀN",
                Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Color.FromArgb(15, 23, 42));
            chartLoaiBan.Titles.Add(title);

            ChartArea area = new ChartArea("AreaLoaiBan");
            area.BackColor = Color.White;
            chartLoaiBan.ChartAreas.Add(area);

            Legend legend = new Legend("LegendLB");
            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.Font = new Font("Segoe UI", 8.8F);
            chartLoaiBan.Legends.Add(legend);

            Series sPie = new Series("LoaiBan")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                LabelForeColor = Color.White
            };
            sPie["PieLabelStyle"] = "Inside";
            sPie.Label = "#PERCENT{P1}";
            sPie.LegendText = "#VALX (#VALY{#,##0} đ)";

            Color[] palette = new Color[]
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(124, 58, 237)
            };

            int colorIdx = 0;
            foreach (DataRow row in dt.Rows)
            {
                string lb = row["LoaiBan"].ToString();
                decimal val = Convert.ToDecimal(row["TongDoanhThu"]);
                int pIdx = sPie.Points.AddXY(lb, val);
                sPie.Points[pIdx].Color = palette[colorIdx % palette.Length];
                sPie.Points[pIdx].ToolTip = string.Format("{0}: {1:N0} VNĐ", lb, val);
                colorIdx++;
            }

            chartLoaiBan.Series.Add(sPie);
        }

        private void LoadGridHieuSuatBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            dgvHieuSuatBan.DataSource = _thongKeBUS.GetHieuSuatBan(tuNgay, denNgay, loaiBan);
        }

        /// <summary>
        /// Biểu đồ 3: Bar (thanh ngang) - Top 5 dịch vụ bán chạy nhất theo số lượng
        /// </summary>
        private void LoadChartTop5DichVu(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = _thongKeBUS.GetTop5DichVuBanChay(tuNgay, denNgay, loaiBan);

            chartTopDichVu.Series.Clear();
            chartTopDichVu.ChartAreas.Clear();
            chartTopDichVu.Legends.Clear();
            chartTopDichVu.Titles.Clear();

            Title title = new Title("TOP 5 DỊCH VỤ BÁN CHẠY NHẤT (THEO SỐ LƯỢNG)",
                Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Color.FromArgb(15, 23, 42));
            chartTopDichVu.Titles.Add(title);

            ChartArea area = new ChartArea("AreaTopDV");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.8F);
            area.AxisX.IsReversed = true; // Bán chạy nhất nằm trên cùng
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisY.Title = "Số lượng bán";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            chartTopDichVu.ChartAreas.Add(area);

            Series sBar = new Series("SoLuongBan")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                LabelForeColor = Color.FromArgb(15, 23, 42)
            };
            sBar["PointWidth"] = "0.58";

            Color[] barColors = new Color[]
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(14, 165, 233),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246)
            };

            int i = 0;
            foreach (DataRow row in dt.Rows)
            {
                string tenDV = row["TenDV"].ToString();
                int sl = Convert.ToInt32(row["TongSoLuong"]);
                decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);

                int idx = sBar.Points.AddXY(tenDV, sl);
                sBar.Points[idx].Color = barColors[i % barColors.Length];
                sBar.Points[idx].Label = string.Format("{0} ({1:N0} đ)", sl, doanhThu);
                i++;
            }

            chartTopDichVu.Series.Add(sBar);
        }

        /// <summary>
        /// Biểu đồ 4: Column (cột đứng) - Phân bổ lượt khách mở bàn theo khung giờ
        /// </summary>
        private void LoadChartKhungGio(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DataTable dt = _thongKeBUS.GetLuotKhachTheoKhungGio(tuNgay, denNgay, loaiBan);

            chartKhungGio.Series.Clear();
            chartKhungGio.ChartAreas.Clear();
            chartKhungGio.Legends.Clear();
            chartKhungGio.Titles.Clear();

            Title title = new Title("PHÂN BỔ LƯỢT KHÁCH MỞ BÀN THEO KHUNG GIỜ",
                Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Color.FromArgb(15, 23, 42));
            chartKhungGio.Titles.Add(title);

            ChartArea area = new ChartArea("AreaKhungGio");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.Interval = 1;
            area.AxisY.Title = "Số lượt mở bàn";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            chartKhungGio.ChartAreas.Add(area);

            Series sCol = new Series("LuotMoBan")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                LabelForeColor = Color.FromArgb(15, 23, 42)
            };
            sCol["PointWidth"] = "0.52";

            foreach (DataRow row in dt.Rows)
            {
                string khung = row["TenKhungGio"].ToString();
                int soLuot = Convert.ToInt32(row["SoLuot"]);
                int idx = sCol.Points.AddXY(khung, soLuot);

                // Tô nổi bật khung giờ vàng 19h-23h
                if (khung == "19h-23h")
                {
                    sCol.Points[idx].Color = Color.FromArgb(234, 88, 12);
                }
                else
                {
                    sCol.Points[idx].Color = Color.FromArgb(59, 130, 246);
                }
            }

            chartKhungGio.Series.Add(sCol);
        }

        private void LoadGridCanhBaoTonKho()
        {
            _dtCanhBaoTonKho = _thongKeBUS.GetCanhBaoTonKho(10);
            dgvCanhBaoTonKho.DataSource = _dtCanhBaoTonKho;
            lblCanhBaoTitle.Text = string.Format(
                "⚠ CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (ĐỒ ĂN && ĐỒ UỐNG CÓ TỒN KHO ≤ 10)  •  Hiện có {0} mặt hàng sắp hết",
                _dtCanhBaoTonKho.Rows.Count);
        }

        private void dgvCanhBaoTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCanhBaoTonKho.Rows[e.RowIndex];
            if (row.Cells["colCbTonKho"].Value == null) return;

            int tonKho = Convert.ToInt32(row.Cells["colCbTonKho"].Value);
            if (tonKho <= 10)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 224, 224);
                e.CellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                e.CellStyle.SelectionBackColor = Color.FromArgb(252, 165, 165);
                e.CellStyle.SelectionForeColor = Color.FromArgb(127, 29, 29);
                e.CellStyle.Font = new Font(dgvCanhBaoTonKho.Font, FontStyle.Bold);
            }
        }

        private void btnXuatCSV_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dtCanhBaoTonKho == null || _dtCanhBaoTonKho.Rows.Count == 0)
                {
                    MessageBox.Show("Không có mặt hàng nào dưới định mức tồn kho (≤ 10) để xuất phiếu nhập.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Lưu phiếu đề xuất nhập kho (CSV UTF-8)";
                    sfd.Filter = "CSV Files (*.csv)|*.csv";
                    sfd.FileName = string.Format("PhieuNhapKho_{0:yyyyMMdd_HHmm}.csv", DateTime.Now);

                    if (sfd.ShowDialog(this) == DialogResult.OK)
                    {
                        _thongKeBUS.XuatPhieuNhapKhoCSV(_dtCanhBaoTonKho, sfd.FileName);
                        MessageBox.Show("Xuất phiếu nhập kho CSV (UTF-8) thành công!\nĐường dẫn: " + sfd.FileName,
                            "Xuất báo cáo thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file CSV:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
