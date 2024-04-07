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

