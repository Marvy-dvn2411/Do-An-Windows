# Hệ thống Quản lý Thi cử (ExamManagement)

Ứng dụng Desktop quản lý tổ chức thi cử xây dựng trên **.NET 10**, **C# Windows Forms**, **Entity Framework Core 10** (100% EF Core, không dùng ADO.NET) và **SQL Server**, theo **mô hình 3 lớp chặt chẽ** kết hợp **Repository Pattern**, **Unit of Work** và **Dependency Injection**.

## 1. Cấu trúc Solution (4 Project)

```text
ExamManagement.sln
├── ExamManagement.Models   # Entities (14 bảng), Enums, DTOs, PasswordHasher (PBKDF2)
├── ExamManagement.DAL      # ExamDbContext (EF Core 10), Fluent API, Repositories, UnitOfWork, Migrations, SeedData
├── ExamManagement.BLL      # Services nghiệp vụ, Chống trùng lịch, Sinh/Trộn đề, Export Excel/Word/PDF
└── ExamManagement.GUI      # Windows Forms (.NET 10), 100% Standard Controls, chuẩn *.Designer.cs + *.resx
```

> **Tách lớp nghiêm ngặt**: `ExamManagement.GUI` chỉ tham chiếu `ExamManagement.BLL` và `ExamManagement.Models`, hoàn toàn không tham chiếu `ExamManagement.DAL` hay `EntityFrameworkCore`.

## 2. Tính năng chính

- **Phân quyền 4 vai trò**: `Admin`, `Giáo vụ`, `Giảng viên` (kiêm Giám thị), `Sinh viên` với mật khẩu băm `PBKDF2-SHA256`.
- **Quản lý danh mục**: Lớp học, Sinh viên (tự tạo tài khoản SV), Giảng viên/Giám thị (tự tạo tài khoản GV), Môn học & Chương, Phòng thi.
- **Ngân hàng câu hỏi**: Hỗ trợ cả **Trắc nghiệm (A/B/C/D)** và **Tự luận**, phân loại Môn học / Chương / Độ khó (Dễ, Trung bình, Khó).
- **Soạn đề & Trộn mã đề**: Chọn câu thủ công hoặc **sinh đề tự động theo ma trận độ khó**, **trộn tạo nhiều mã đề** (đảo thứ tự câu hỏi và đảo đáp án A/B/C/D tự ánh xạ lại đáp án đúng), xem trước và xuất ra **Word (`.docx`)** & **PDF (`.pdf`)** kèm bảng đáp án.
- **Xếp lịch Ca thi & Chống trùng lịch**:
  - Kiểm tra tự động 4 loại xung đột: **trùng Phòng thi**, **trùng Giám thị 1/2**, **trùng lịch Sinh viên** (cùng giờ hoặc trùng môn trong cùng kỳ thi), và **vượt sức chứa phòng**.
  - **Phân bổ thí sinh tự động** theo Lớp kèm tự sinh **Số báo danh (SBD)** và xuất danh sách phòng thi ra **Excel (`.xlsx`)**.
- **Nhập điểm, Khóa điểm & Kiểm toán**:
  - Thang điểm 10 (`0.00 - 10.00`), trạng thái dự thi (`Chưa thi / Có mặt / Vắng thi / Đình chỉ`), tự tính Đậu/Rớt & Xếp loại.
  - Cơ chế **Khóa bảng điểm** (chỉ Giáo vụ / Admin mở khóa được) và **Lịch sử sửa điểm (`ScoreAuditLog`)** bắt buộc nhập lý do khi chỉnh sửa điểm đã nhập.
- **Lịch coi thi Giám thị & Cổng Sinh viên**: Giảng viên xem lịch coi thi + danh sách phòng thi; Sinh viên tra cứu lịch thi, SBD, phòng thi và kết quả điểm.
- **Thống kê, Biểu đồ & Xuất báo cáo**: Dashboard KPI, biểu đồ cột Phổ điểm & biểu đồ tròn Tỷ lệ Đậu/Rớt (vẽ GDI+ trên `Panel` chuẩn), xuất báo cáo tổng hợp nhiều sheet ra **Excel (`.xlsx`)**.

## 3. Cấu hình SQL Server & Chạy ứng dụng

- Chuỗi kết nối mặc định nằm trong `ExamManagement.GUI/appsettings.json`:
  ```json
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ExamManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
  ```
- Khi chạy ứng dụng lần đầu, hệ thống tự động gọi EF Core `MigrateAsync()` để tạo database `ExamManagementDb` và nạp sẵn dữ liệu mẫu đầy đủ cho cả 4 vai trò.
- Nếu máy bạn dùng SQL Server instance khác (ví dụ `localhost` hoặc `(localdb)\MSSQLLocalDB`) hoặc SQL Authentication (`sa`), hãy nhấn nút **"Cấu hình kết nối SQL Server..."** ngay trên màn hình Đăng nhập.

### Tài khoản mẫu có sẵn

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Admin | `admin` | `Admin@123` |
| Giáo vụ | `giaovu` | `Giaovu@123` |
| Giảng viên 1 | `gv001` | `Gv@123456` |
| Giảng viên 2 | `gv002` | `Gv@123456` |
| Sinh viên 1 | `sv001` | `Sv@123456` |
| Sinh viên 2 | `sv002` | `Sv@123456` |

## 4. Làm việc với Windows Forms Designer trong Visual Studio

- Mở `ExamManagement.sln` bằng Visual Studio 2022/2026 (đã cài workload *.NET desktop development*).
- Mọi `Form` trong `ExamManagement.GUI/Forms` và `UserControl` trong `ExamManagement.GUI/Controls` đều có đủ bộ 3 file chuẩn `*.cs`, `*.Designer.cs`, `*.resx`, có constructor không tham số, sử dụng 100% WinForms Standard Controls của `.NET 10` nên có thể nhấp đúp mở chỉnh sửa trực tiếp bằng **Windows Forms Designer**.
