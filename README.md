# Hệ thống Quản lý Bàn Bida & Dịch vụ Giải trí (Billiards Club Management System)

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet)
![C# WinForms](https://img.shields.io/badge/C%23-WinForms-239120?logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019%2B-CC2927?logo=microsoftsqlserver)
![Architecture](<https://img.shields.io/badge/Architecture-3--Tier%20(DTO%20%7C%20DAL%20%7C%20BUS%20%7C%20GUI)-0D6EFD>)

## 1. Thông tin sinh viên & Đồ án

| Thông tin                  | Chi tiết                                                                                                                                                                                |
| :------------------------- | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Tên đề tài**             | Hệ thống Quản lý Bàn Bida & Dịch vụ Giải trí (Billiards Club Management System)                                                                                                         |
| **Sinh viên thực hiện**    | **Lại Thanh Long**                                                                                                                                                                      |
| **Mã số sinh viên (MSSV)** | **24810310231**                                                                                                                                                                         |
| **Lớp**                    | **D19CNPM3**                                                                                                                                                                            |
| **Công nghệ sử dụng**      | C# WinForms (.NET Framework 4.8), ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction`), MS Chart (`System.Windows.Forms.DataVisualization.Charting`), SQL Server |
| **Kiến trúc phần mềm**     | Mô hình 3 lớp chuẩn: **DTO → DAL → BUS → GUI**                                                                                                                                          |

---

## 2. Video Demo Ứng Dụng

> 🎬 **Link Video Demo (YouTube / Google Drive):** _[Chèn link video demo tại đây](https://drive.google.com/file/d/1ggIIPB3cu10aTk5jU8JxaKNlb7CL3YdL/view?usp=sharing)_ đã chèn link rồi ạ

---

## 3. Cấu trúc thư mục dự án

```text
D19CNPM3_24810310231_LaiThanhLong_BilliardsClub/
├── .gitignore
├── README.md
├── Database/
│   └── ScriptDB.sql              # Script khởi tạo CSDL BilliardsDB (4 bảng + dữ liệu mẫu 7 ngày)
├── docs/
│   ├── 01_so_do_ban.png          # Sơ đồ bàn bida trực quan (Trống / Đang chơi / Bảo trì)
│   ├── 02_goi_dich_vu.png        # Gọi đồ uống, đồ ăn, thuê phụ kiện (Disconnected Model)
│   ├── 03_thanh_toan.png         # Form xác nhận thanh toán tự động (block 15 phút)
│   ├── 04_bao_cao_doanh_thu.png  # Báo cáo KPI, biểu đồ doanh thu & hiệu suất bàn
│   └── 05_canh_bao_ton_kho.png   # Top 5 dịch vụ, khung giờ cao điểm & cảnh báo tồn kho
└── src/
    ├── BilliardsClub.sln         # Visual Studio Solution
    ├── DTO/                      # Data Transfer Objects
    │   ├── BanBidaDTO.cs
    │   ├── MenuDichVuDTO.cs
    │   ├── HoaDonDTO.cs
    │   └── ChiTietHoaDonDTO.cs
    ├── DAL/                      # Data Access Layer (ADO.NET & SqlTransaction)
    │   ├── DBConnection.cs
    │   ├── BanBidaDAL.cs
    │   ├── MenuDichVuDAL.cs
    │   ├── HoaDonDAL.cs
    │   └── ThongKeDAL.cs
    ├── BUS/                      # Business Logic Layer (Validation, tính tiền, kiểm kho, CSV)
    │   ├── BanBidaBUS.cs
    │   ├── MenuDichVuBUS.cs
    │   ├── HoaDonBUS.cs
    │   └── ThongKeBUS.cs
    └── GUI/                      # Presentation Layer (WinForms & Charting)
        ├── App.config
        ├── Program.cs
        ├── frmMain.cs / frmMain.Designer.cs
        ├── frmThanhToan.cs / frmThanhToan.Designer.cs
        ├── frmQuanLyMenu.cs / frmQuanLyMenu.Designer.cs
        └── frmStatistics.cs / frmStatistics.Designer.cs
```

---

## 4. Các chức năng chính đã triển khai

1. **Sơ đồ Bàn Bida Trực Quan & Quản lý Bàn (`frmMain`)**:
   - Sinh nút bàn động (`Button`) trong `FlowLayoutPanel` từ bảng `BanBida`.
   - Hiển thị trực quan 3 trạng thái: **Trống** (Xanh lá `#28A745`), **Đang chơi** (Đỏ cam `#DC3545`, kèm đồng hồ đếm giờ `hh:mm:ss` cập nhật mỗi giây qua `Timer`), **Bảo trì** (Xám `#6C757D`, vô hiệu hóa).
   - Nghiệp vụ **Mở bàn** và **Chuyển bàn** được bảo vệ toàn vẹn bằng `SqlTransaction`.
2. **Gọi Đồ Uống / Đồ Ăn / Thuê Phụ Kiện (Disconnected Model)**:
   - Nạp chi tiết hóa đơn bằng `SqlDataAdapter` vào `DataTable` hiển thị trên `DataGridView` (`AutoGenerateColumns = false`).
   - Cộng dồn số lượng khi gọi trùng món, hỗ trợ giảm số lượng hoặc xóa món khỏi hóa đơn đang mở.
   - Kiểm tra chặt chẽ tồn kho tại tầng `BUS` đối với nhóm **Đồ ăn** và **Đồ uống**; bỏ qua kiểm tra/trừ kho đối với nhóm **Phụ kiện**.
3. **Tính Tiền & Thanh Toán Nguyên Tử (`frmThanhToan` + `SqlTransaction`)**:
   - Quy tắc tính giờ: `TongPhut = (GioKetThuc - GioBatDau).TotalMinutes`, làm tròn lên theo **block 15 phút** (tối thiểu 0.25 giờ = 15 phút: `Math.Ceiling(TongPhut / 15.0) * 0.25`).
   - Hỗ trợ nhập giảm giá (VNĐ) và tự động tính lại tổng thanh toán.
   - Thực thi `SqlTransaction`: cập nhật hóa đơn (`TrangThai = 1`), tự động trừ `TonKho` trong `MenuDichVu` (bỏ qua `Phụ kiện`), chuyển trạng thái bàn về `Trống`; `Rollback()` an toàn khi có ngoại lệ.
4. **Quản lý Menu Dịch vụ & Nhập Kho (`frmQuanLyMenu`)**:
   - Đầy đủ chức năng CRUD (Thêm / Sửa / Xóa) và nhập nhanh tồn kho, tự động bôi đỏ các mặt hàng sắp hết (`TonKho <= 10`).
5. **Phân hệ Báo cáo & Thống kê Kinh doanh (`frmStatistics`)**:
   - Bộ lọc linh hoạt theo **Từ ngày – Đến ngày** và **Loại bàn**.
   - 4 thẻ **KPI** tổng quan: Tổng doanh thu, Doanh thu tiền giờ, Doanh thu dịch vụ, Tổng lượt khách (Hóa đơn).
   - 4 biểu đồ chuẩn `System.Windows.Forms.DataVisualization.Charting`:
     - **StackedColumn**: Doanh thu theo ngày (Tiền giờ chơi vs Tiền dịch vụ).
     - **Pie**: Tỷ trọng doanh thu theo loại bàn (Pool, Carom, Snooker).
     - **Bar (ngang)**: Top 5 dịch vụ bán chạy nhất theo số lượng.
     - **Column (đứng)**: Phân bổ lượt khách mở bàn theo 5 khung giờ (`08h-12h`, `12h-16h`, `16h-19h`, `19h-23h`, `Sau 23h`).
   - Bảng **Hiệu suất khai thác từng bàn** và bảng **Cảnh báo tồn kho dưới định mức (≤ 10)** tô đỏ nổi bật qua sự kiện `CellFormatting`, kèm chức năng **Xuất phiếu nhập kho (CSV UTF-8)**.

---

## 5. Hình ảnh minh họa giao diện ứng dụng

### 5.1. Sơ đồ bàn bida trực quan (Trống – Đang chơi – Bảo trì)

![Sơ đồ bàn bida trực quan](docs/01_so_do_ban.png)

### 5.2. Gọi đồ uống / đồ ăn / thuê phụ kiện

![Gọi dịch vụ và chi tiết hóa đơn](docs/02_goi_dich_vu.png)

### 5.3. Hộp thoại xác nhận thanh toán tự động (làm tròn block 15 phút)

![Xác nhận thanh toán hóa đơn](docs/03_thanh_toan.png)

### 5.4. Báo cáo doanh thu, KPI, cơ cấu loại bàn & hiệu suất khai thác bàn

![Báo cáo doanh thu và hiệu suất bàn](docs/04_bao_cao_doanh_thu.png)

### 5.5. Top 5 dịch vụ bán chạy, khung giờ cao điểm & cảnh báo tồn kho (CSV)

![Top dịch vụ, khung giờ và cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)

---

## 6. Hướng dẫn cài đặt & chạy dự án

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server

Mở **PowerShell / Command Prompt** tại thư mục gốc của dự án và chạy lệnh sau (hoặc mở file `Database/ScriptDB.sql` trong SSMS và bấm **Execute**):

```powershell
sqlcmd -S "ADMIN-PC\KTEAM" -E -i "Database\ScriptDB.sql"
```

> **Lưu ý cấu hình kết nối:** Chuỗi kết nối mặc định trong `src/GUI/App.config` và `src/DAL/DBConnection.cs` là:
> `Data Source=ADMIN-PC\KTEAM;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;`
> Nếu chạy trên máy có tên SQL Server Instance khác, vui lòng cập nhật `Data Source` tương ứng trong `src/GUI/App.config`.

### Bước 2: Build và Chạy ứng dụng

- **Cách 1 – Bằng Visual Studio:**
  1. Mở file `src/BilliardsClub.sln` bằng Visual Studio 2019/2022+.
  2. Nhấn chuột phải vào project `GUI` → chọn **Set as Startup Project**.
  3. Nhấn **F5** (hoặc **Ctrl + F5**) để biên dịch và khởi chạy.
- **Cách 2 – Bằng dòng lệnh (.NET CLI / MSBuild):**
  ```powershell
  dotnet build src\BilliardsClub.sln -c Debug
  .\src\GUI\bin\Debug\net48\GUI.exe
  ```
