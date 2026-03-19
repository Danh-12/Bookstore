# Hướng Dẫn Deploy Lên Somee.com - bookstore01.somee.com

## Checklist Deploy

- [ ] Đăng nhập Somee Control Panel
- [ ] Tạo SQL Server database
- [ ] Ghi lại thông tin database (server, username, password, database name)
- [ ] Publish project ở Release mode
- [ ] Cập nhật connection string trong Web.config
- [ ] Upload files lên Somee qua FTP hoặc File Manager
- [ ] Chạy database migration
- [ ] Kiểm tra website hoạt động
- [ ] Đổi mật khẩu các tài khoản mặc định

---

## Chi Tiết Từng Bước

### Bước 1: Lấy Thông Tin Database Từ Somee

1. Đăng nhập: https://somee.com
2. Vào Control Panel của bookstore01.somee.com
3. Click **SQL Server** hoặc **Database**
4. Tạo database mới (nếu chưa có)
5. Ghi lại thông tin sau:

```
SQL Server: SQLXXXX.somee.com\MSSQL2014
Database Name: db_bookstore01 (hoặc tên bạn chọn)
Username: [username Somee cung cấp]
Password: [password của bạn]
```

### Bước 2: Publish Project

**Trong Visual Studio:**

1. Right-click vào project `bookstore`
2. Chọn **Publish...**
3. Chọn **Folder** làm publish method
4. Chọn thư mục: `C:\Publish\Bookstore` (hoặc thư mục khác)
5. Trong **Configuration**, chọn **Release**
6. Click **Publish**

**Hoặc dùng PowerShell Script:**

```powershell
.\Publish-Project.ps1 -OutputPath "C:\Publish\Bookstore" -Configuration "Release"
```

### Bước 3: Cập Nhật Web.config

Mở file `Web.config` trong thư mục vừa publish và cập nhật connection string:

```xml
<connectionStrings>
  <add name="WebOnlineBookstore1" 
       connectionString="Data Source=SQLXXXX.somee.com\MSSQL2014;Initial Catalog=db_bookstore01;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**Lưu ý:** Thay các giá trị sau bằng thông tin thực tế:
- `SQLXXXX` → SQL Server name từ Somee
- `db_bookstore01` → Database name bạn đã tạo
- `YOUR_USERNAME` → Username từ Somee
- `YOUR_PASSWORD` → Password của bạn

### Bước 4: Upload Files Lên Somee

**Dùng FTP:**

1. Lấy thông tin FTP từ Somee Control Panel:
   - FTP Server: `ftp.somee.com` (hoặc thông tin Somee cung cấp)
   - FTP Username: username của bạn
   - FTP Password: password của bạn

2. Dùng FileZilla hoặc FTP client:
   - Kết nối với thông tin trên
   - Upload **TẤT CẢ** files và folders từ thư mục publish lên thư mục gốc

**Dùng File Manager:**

1. Vào Somee Control Panel → File Manager
2. Upload từng file/folder qua giao diện web
3. ⚠️ Mất nhiều thời gian nếu có nhiều files

**Các files/folders cần upload:**
- ✅ bin/ (folder)
- ✅ Content/ (folder)
- ✅ Scripts/ (folder)
- ✅ Views/ (folder)
- ✅ Web.config
- ✅ Global.asax
- ✅ Tất cả các files .dll, .pdb trong bin/

### Bước 5: Chạy Database Migration

**Cách 1: Từ Visual Studio (Khuyên dùng)**

1. Tạm thời cập nhật connection string trong `Web.config` local với connection string của Somee
2. Mở **Package Manager Console** trong Visual Studio
3. Chạy lệnh:

```powershell
Update-Database -ConnectionString "Data Source=SQLXXXX.somee.com\MSSQL2014;Initial Catalog=db_bookstore01;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;" -ConnectionProviderName "System.Data.SqlClient"
```

4. Sau khi migration xong, đổi lại connection string về LocalDB (để tiếp tục develop)

**Cách 2: Dùng SQL Script**

1. Export database từ LocalDB:
   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -d "WebOnlineBookstore1" -Q "BACKUP DATABASE [WebOnlineBookstore1] TO DISK='C:\backup.bak'"
   ```

2. Hoặc dùng SQL Server Management Studio để export schema và data

3. Import vào Somee SQL Server qua control panel hoặc SQL script

### Bước 6: Kiểm Tra Website

1. Truy cập: **https://bookstore01.somee.com**
2. Kiểm tra:
   - ✅ Website load được
   - ✅ Không có lỗi 500
   - ✅ Database connection hoạt động
   - ✅ Đăng nhập được với tài khoản admin

### Bước 7: Đổi Mật Khẩu Mặc Định

⚠️ **QUAN TRỌNG:** Đổi mật khẩu ngay sau khi deploy!

Các tài khoản mặc định:
- Admin: `admin@bonphuong.com` / `Admin123!`
- User: `user@bonphuong.com` / `User123!`
- Manager: `manager@bonphuong.com` / `Manager123!`

---

## Connection String Mẫu Cho Somee

Một số format connection string có thể dùng cho Somee:

**Format 1 (Khuyên dùng):**
```
Data Source=SQLXXXX.somee.com\MSSQL2014;Initial Catalog=db_bookstore01;User Id=username;Password=password;
```

**Format 2:**
```
workstation id=bookstore01.somee.com;packet size=4096;data source=SQLXXXX.somee.com\MSSQL2014;initial catalog=db_bookstore01;user id=username;pwd=password;
```

**Format 3 (Nếu không có instance):**
```
Data Source=SQLXXXX.somee.com;Initial Catalog=db_bookstore01;User Id=username;Password=password;
```

Nếu format này không hoạt động, thử format khác hoặc liên hệ Somee support.

---

## Troubleshooting

### Lỗi: "Cannot connect to database"

**Giải pháp:**
1. Kiểm tra SQL Server name có đúng không
2. Kiểm tra username/password
3. Kiểm tra database name có đúng không
4. Kiểm tra firewall settings trong Somee (cho phép connection từ bên ngoài)
5. Thử format connection string khác

### Lỗi: "The application failed to initialize"

**Giải pháp:**
1. Kiểm tra file `Global.asax` có trong thư mục gốc không
2. Kiểm tra folder `bin` có đầy đủ DLL không
3. Kiểm tra `Web.config` có lỗi cú pháp không
4. Restart application trong Somee control panel

### Lỗi: "404 Not Found"

**Giải pháp:**
1. Kiểm tra file `Views` đã được upload đầy đủ chưa
2. Kiểm tra routing trong `RouteConfig.cs`
3. Kiểm tra file `Web.config` có đúng không

### Lỗi: "500 Internal Server Error"

**Giải pháp:**
1. Xem error log trong Somee control panel
2. Kiểm tra connection string
3. Kiểm tra các dependencies trong `packages.config` có được include trong `bin` không
4. Tạm thời bật `debug="true"` để xem lỗi chi tiết (nhớ tắt lại sau)

### Website Chạy Chậm

**Giải pháp:**
1. Optimize images (compress, resize)
2. Minify CSS và JavaScript
3. Enable caching trong `Web.config`
4. Kiểm tra database queries có optimize không
5. Somee free có thể có giới hạn về performance

---

## Sau Khi Deploy

1. ✅ Test tất cả các chức năng chính
2. ✅ Test đăng nhập/đăng ký
3. ✅ Test thêm sản phẩm vào giỏ hàng
4. ✅ Test thanh toán (nếu có)
5. ✅ Test admin panel
6. ✅ Kiểm tra email sending (nếu có)
7. ✅ Đổi mật khẩu mặc định
8. ✅ Backup database định kỳ

---

## Backup

**Backup Database:**
- Somee có thể cung cấp tool backup trong control panel
- Hoặc export qua SQL Server Management Studio

**Backup Files:**
- Download toàn bộ files từ FTP định kỳ
- Backup `Web.config` đặc biệt quan trọng

---

## Cập Nhật Website

Khi cần update:

1. Publish lại project với thay đổi mới
2. Upload files thay đổi lên Somee (hoặc upload lại toàn bộ)
3. Nếu có thay đổi database, chạy migration mới
4. Test lại website

---

## Liên Hệ Hỗ Trợ

- Somee Support: https://somee.com/Support
- Somee Documentation: https://somee.com/Help
- Somee Forum: Kiểm tra forum Somee để tìm giải pháp

---

## Checklist Cuối Cùng

- [ ] Website hoạt động tại bookstore01.somee.com
- [ ] Database connection thành công
- [ ] Có thể đăng nhập với tài khoản admin
- [ ] Tất cả chức năng chính hoạt động
- [ ] Đã đổi mật khẩu mặc định
- [ ] Đã backup database và files
- [ ] Đã tắt debug mode
- [ ] Đã test trên mobile (nếu cần)

🎉 **Chúc mừng! Website của bạn đã được deploy thành công!**

