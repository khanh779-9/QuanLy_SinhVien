# CampusOne

Ứng dụng WinForms quản lý sinh viên, viết trên .NET Framework 4.8 + DevExpress 24.1, dữ liệu lưu ở SQL Server. Toàn bộ truy vấn đi qua stored procedure; client không tự ghép SQL.

Repo gồm hai phần: `database/` (script tạo CSDL) và `CampusOne/` (mã nguồn ứng dụng).

## Yêu cầu

- Windows 10/11
- Visual Studio 2022, có workload ".NET desktop development"
- SQL Server 2016 trở lên (đang chạy thử trên SQL Server 2019 Developer)
- DevExpress 24.1, mặc định cài ở `C:\Program Files\DevExpress 24.1\Components\Bin\Framework`

Đường dẫn DevExpress nằm trong property `DevExpressRoot` của `CampusOne.csproj`. Cài ở chỗ khác thì sửa lại một dòng đó, hoặc build kèm tham số:

```
msbuild CampusOne-System.sln /p:DevExpressRoot="D:\DevExpress\Bin\Framework"
```

## Tài khoản mẫu

| Đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `Admin@123` | Quản trị, thấy mọi chức năng |
| `giaovu` | `GiaoVu@123` | Giáo vụ, không quản lý tài khoản và phân quyền |
| `gv01` / `gv03` | `GiangVien@123` | Giảng viên, xem lớp và nhập điểm |
| `sv01` / `sv02` / `sv03` | `SinhVien@123` | Sinh viên, xem điểm và đăng ký học phần |

Đổi mật khẩu bằng nút "Đổi mật khẩu" ở góc phải header sau khi đăng nhập. Mật khẩu lưu dạng `SHA2_256(salt + mật khẩu)`, salt 16 byte sinh ngẫu nhiên cho từng tài khoản, phần băm thực hiện trong stored procedure nên mật khẩu gốc không đi qua client dưới dạng lưu trữ nào.

## Cấu trúc thư mục

```
CampusOne-System.sln
database/
  database_gen.sql     toàn bộ script: bảng, hàm, view, procedure
CampusOne/
  Data/
    Db.cs              gọi proc, phân trang, ghi nhật ký
    AppSession.cs      tài khoản đang đăng nhập + tập quyền
    ModuleCatalog.cs   khai báo cột và màn hình
    Lookups.cs         dữ liệu cho các ô tra cứu
  UI/
    LoginForm.cs       đăng nhập
    MainForm.cs        header, menu trái, vùng nội dung
    BaseModuleView.cs  màn hình danh sách dùng chung
    EditDialog.cs      form thêm/sửa dựng theo metadata
    UiKit.cs           helper tạo control, style lưới
    Views/             các màn hình có xử lý riêng
  Program.cs
```

