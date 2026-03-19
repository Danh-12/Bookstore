# Hướng Dẫn Deploy Project Bookstore Lên Web

## Tổng Quan
Đây là project ASP.NET MVC 5 sử dụng .NET Framework 4.8. Có nhiều cách để deploy project này lên web.

**Domain của bạn:** bookstore01.somee.com

## Các Phương Án Deploy

### Phương Án 0: Deploy Lên Somee.com (Khuyên Dùng Cho Domain Của Bạn) ⭐

#### Domain: bookstore01.somee.com

#### Ưu điểm:
- Miễn phí
- Hỗ trợ ASP.NET MVC và .NET Framework 4.8
- Có sẵn SQL Server database
- Dễ dàng upload files

#### Yêu cầu:
- Tài khoản Somee.com (đăng ký tại https://somee.com)
- FTP client hoặc File Manager
- Thông tin database từ Somee control panel

#### Các bước thực hiện:

1. **Đăng nhập Somee Control Panel:**
   - Truy cập https://somee.com và đăng nhập
   - Vào **Control Panel** của domain bookstore01.somee.com

2. **Tạo Database:**
   - Vào **SQL Server** trong control panel
   - Tạo database mới (ví dụ: `db_bookstore01` hoặc tên Somee cung cấp)
   - Ghi lại thông tin:
     - Database name
     - SQL Server name (thường là `SQLXXXX.somee.com` hoặc `SQLXXXX.somee.com\MSSQL2014`)
     - Username
     - Password

3. **Publish Project:**
   ```
   - Mở project trong Visual Studio
   - Click chuột phải vào project → Publish
   - Chọn "Folder"
   - Chọn thư mục để publish (ví dụ: C:\Publish\Bookstore)
   - Chọn "Release" configuration
   - Click Publish
   ```

4. **Cập nhật Connection String:**
   - Mở file `Web.config` trong thư mục publish
   - Tìm và thay thế connection string với thông tin từ Somee:
   
   **Format connection string cho Somee:**
   ```xml
   <connectionStrings>
     <add name="WebOnlineBookstore1" 
          connectionString="workstation id=bookstore01.somee.com;packet size=4096;data source=SQLXXXX.somee.com\MSSQL2014;initial catalog=db_bookstore01;user id=YOUR_USERNAME;pwd=YOUR_PASSWORD;" 
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
   
   **Hoặc format đơn giản hơn (nếu Somee cung cấp):**
   ```xml
   <connectionStrings>
     <add name="WebOnlineBookstore1" 
          connectionString="Data Source=SQLXXXX.somee.com\MSSQL2014;Initial Catalog=db_bookstore01;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;" 
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
   
   ⚠️ **Lưu ý:** Thay `SQLXXXX`, `db_bookstore01`, `YOUR_USERNAME`, `YOUR_PASSWORD` bằng thông tin thực tế từ Somee control panel.

5. **Cấu hình Web.config cho Production:**
   - Đảm bảo `debug="false"` trong `<compilation>` tag
   - Kiểm tra các settings khác đã phù hợp

6. **Upload Files Lên Somee:**
   
   **Cách 1: Dùng FTP**
   - Lấy thông tin FTP từ Somee control panel:
     - FTP Server: thường là `ftp.somee.com`
     - FTP Username: tên domain hoặc username Somee cung cấp
     - FTP Password: password của bạn
   - Dùng FileZilla hoặc FTP client khác để upload
   - Upload **tất cả files và folders** từ thư mục publish lên thư mục gốc của website
   
   **Cách 2: Dùng File Manager trong Control Panel**
   - Vào **File Manager** trong Somee control panel
   - Upload files qua giao diện web
   - ⚠️ Lưu ý: Có thể mất nhiều thời gian cho nhiều files

7. **Chạy Database Migration:**
   
   **Cách 1: Từ Visual Studio (Khuyên dùng)**
   - Cập nhật connection string trong `Web.config` local với connection string của Somee
   - Mở Package Manager Console trong Visual Studio
   - Chạy lệnh:
     ```powershell
     Update-Database -ConnectionString "Data Source=SQLXXXX.somee.com\MSSQL2014;Initial Catalog=db_bookstore01;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;" -ConnectionProviderName "System.Data.SqlClient"
     ```
   
   **Cách 2: Dùng SQL Script**
   - Export database schema từ LocalDB
   - Import vào Somee SQL Server qua control panel

8. **Kiểm tra Website:**
   - Truy cập: https://bookstore01.somee.com
   - Kiểm tra xem website có hoạt động không
   - Đăng nhập với tài khoản admin để kiểm tra

9. **Cấu hình Domain (Nếu cần):**
   - Đảm bảo domain bookstore01.somee.com đã được cấu hình đúng
   - Kiểm tra trong Somee control panel → Domain Settings

#### Lưu Ý Đặc Biệt Cho Somee:

1. **File Upload:**
   - Một số file có thể cần upload riêng
   - Đảm bảo upload cả folder `bin`, `Content`, `Scripts`, `Views`
   - Không upload folder `App_Data` trừ khi cần thiết

2. **Database Limitations:**
   - Somee có giới hạn về kích thước database (thường 10MB - 50MB tùy gói)
   - Kiểm tra giới hạn trong control panel

3. **Application Pool:**
   - Somee tự động quản lý Application Pool
   - Có thể cần restart application nếu có thay đổi

4. **Performance:**
   - Somee free có thể có giới hạn về traffic và performance
   - Cân nhắc optimize images và CSS/JS

5. **Error Logging:**
   - Kiểm tra error logs trong Somee control panel nếu có lỗi
   - Có thể cần bật custom errors để xem lỗi chi tiết trong development

#### Troubleshooting Cho Somee:

**Lỗi "Could not find connection string":**
- Kiểm tra connection string trong `Web.config` có đúng format không
- Đảm bảo không có khoảng trắng thừa
- Thử format khác nếu format hiện tại không hoạt động

**Lỗi "Database not found":**
- Kiểm tra database đã được tạo trong Somee control panel chưa
- Kiểm tra username/password có đúng không
- Kiểm tra SQL Server name có đúng không

**Lỗi 500 Internal Server Error:**
- Kiểm tra file `Web.config` có lỗi cú pháp không
- Kiểm tra connection string
- Kiểm tra các DLL trong folder `bin` có đầy đủ không
- Xem error log trong Somee control panel

**Website không load:**
- Kiểm tra files đã được upload đầy đủ chưa
- Kiểm tra file `Global.asax` có trong thư mục gốc không
- Kiểm tra Application Pool status trong Somee control panel
- Thử restart application trong control panel

---

### Phương Án 1: Deploy Lên Azure App Service (Khuyên Dùng)

#### Ưu điểm:
- Dễ dàng, nhanh chóng
- Tự động scale
- Hỗ trợ CI/CD
- Miễn phí cho tài khoản Azure mới

#### Các bước thực hiện:

1. **Chuẩn bị:**
   - Đăng ký tài khoản Azure tại https://azure.microsoft.com/
   - Cài đặt Azure SDK cho Visual Studio

2. **Publish từ Visual Studio:**
   ```
   - Mở project trong Visual Studio
   - Click chuột phải vào project → Publish
   - Chọn "Azure" → "Azure App Service"
   - Tạo App Service mới hoặc chọn App Service có sẵn
   - Chọn "Release" configuration
   - Click Publish
   ```

3. **Cấu hình Database:**
   - Tạo Azure SQL Database hoặc SQL Server
   - Cập nhật connection string trong Azure Portal:
     ```
     Settings → Configuration → Connection strings
     ```
   - Cập nhật connection string với format:
     ```
     Server=tcp:YOUR_SERVER.database.windows.net;Database=WebOnlineBookstore1;User ID=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
     ```

4. **Chạy Migration:**
   - Mở Package Manager Console trong Visual Studio
   - Chạy lệnh:
     ```
     Update-Database
     ```

---

### Phương Án 2: Deploy Lên IIS Server

#### Yêu cầu:
- Windows Server với IIS 8.0 trở lên
- .NET Framework 4.8
- SQL Server hoặc SQL Server Express

#### Các bước thực hiện:

1. **Chuẩn bị Server:**
   - Cài đặt IIS và các thành phần cần thiết:
     - ASP.NET 4.8
     - .NET Extensibility 4.8
     - ISAPI Extensions
     - ISAPI Filters
   - Cài đặt SQL Server

2. **Publish Project:**
   ```
   - Mở project trong Visual Studio
   - Click chuột phải vào project → Publish
   - Chọn "IIS, FTP, etc."
   - Chọn "Release" configuration
   - Chọn thư mục để publish (ví dụ: C:\inetpub\wwwroot\bookstore)
   - Click Publish
   ```

3. **Cấu hình IIS:**
   - Mở IIS Manager
   - Tạo Application Pool mới:
     - Tên: "BookstoreAppPool"
     - .NET CLR Version: v4.0
     - Managed Pipeline Mode: Integrated
   - Tạo Website hoặc Application mới:
     - Trỏ đến thư mục đã publish
     - Application Pool: BookstoreAppPool
     - Port: 80 (hoặc port khác)

4. **Cấu hình Connection String:**
   - Sửa file `Web.config` trong thư mục publish
   - Cập nhật connection string:
     ```xml
     <connectionStrings>
       <add name="WebOnlineBookstore1" 
            connectionString="Data Source=YOUR_SERVER;Initial Catalog=WebOnlineBookstore1;User Id=YOUR_USER;Password=YOUR_PASSWORD;" 
            providerName="System.Data.SqlClient" />
     </connectionStrings>
     ```

5. **Cấu hình Quyền:**
   - Cấp quyền cho Application Pool Identity:
     - Quyền đọc/ghi cho thư mục App_Data (nếu có)
     - Quyền đọc cho toàn bộ thư mục website

6. **Chạy Migration:**
   - Copy connection string từ server vào `Web.config` local
   - Chạy migration từ Visual Studio:
     ```
     Update-Database
     ```

---

### Phương Án 3: Deploy Lên Shared Hosting

#### Các bước thực hiện:

1. **Publish Project:**
   ```
   - Mở project trong Visual Studio
   - Click chuột phải vào project → Publish
   - Chọn "Folder"
   - Chọn thư mục để publish
   - Chọn "Release" configuration
   - Click Publish
   ```

2. **Upload Files:**
   - Upload toàn bộ files trong thư mục publish lên hosting
   - Thông thường qua FTP hoặc File Manager của hosting

3. **Cấu hình:**
   - Cập nhật connection string trong `Web.config`
   - Đảm bảo hosting hỗ trợ .NET Framework 4.8
   - Cấu hình database từ control panel của hosting

---

## Các Bước Chung Cho Tất Cả Phương Án

### 1. Build Project ở Release Mode
```
- Visual Studio → Build → Configuration Manager
- Đổi Configuration từ Debug sang Release
- Build Solution (Ctrl+Shift+B)
```

### 2. Cập Nhật Connection String
Cần cập nhật connection string trong `Web.config` hoặc qua biến môi trường:

**Format cho SQL Server:**
```xml
<connectionStrings>
  <add name="WebOnlineBookstore1" 
       connectionString="Data Source=YOUR_SERVER;Initial Catalog=WebOnlineBookstore1;User Id=YOUR_USER;Password=YOUR_PASSWORD;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**Format cho Azure SQL:**
```xml
<connectionStrings>
  <add name="WebOnlineBookstore1" 
       connectionString="Server=tcp:YOUR_SERVER.database.windows.net;Database=WebOnlineBookstore1;User ID=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Chạy Database Migration
Sau khi deploy, cần chạy migration để tạo/cập nhật database:

```powershell
# Mở Package Manager Console trong Visual Studio
Update-Database -ConnectionString "YOUR_CONNECTION_STRING" -ConnectionProviderName "System.Data.SqlClient"
```

Hoặc có thể chạy migration tự động bằng cách thêm vào `Application_Start` trong `Global.asax.cs`.

### 4. Cấu Hình Email (Nếu cần)
Cập nhật thông tin SMTP trong `Web.config`:
```xml
<system.net>
  <mailSettings>
    <smtp from="your-email@gmail.com">
      <network host="smtp.gmail.com" port="587" 
               userName="your-email@gmail.com" 
               password="your-app-password" 
               enableSsl="true" />
    </smtp>
  </mailSettings>
</system.net>
```

### 5. Kiểm Tra File Web.Release.config
File `Web.Release.config` đã được cấu hình để:
- Tắt debug mode
- Bật custom errors (ẩn lỗi chi tiết cho người dùng)
- Sẵn sàng cho production

---

## Lưu Ý Quan Trọng

### Bảo Mật:
1. **Không commit thông tin nhạy cảm:**
   - Connection strings
   - API keys
   - Email passwords
   
2. **Sử dụng Azure Key Vault hoặc biến môi trường** cho production

3. **Đảm bảo HTTPS** cho production

### Performance:
1. Bật compression trong IIS
2. Cấu hình caching cho static files
3. Optimize images và CSS/JS

### Monitoring:
1. Thiết lập logging
2. Cấu hình error tracking (Application Insights cho Azure)
3. Monitor database performance

---

## Troubleshooting

### Lỗi 500 Internal Server Error:
- Kiểm tra connection string
- Kiểm tra quyền truy cập file/folder
- Xem chi tiết lỗi trong Event Viewer (IIS) hoặc Application Insights (Azure)

### Lỗi Database Connection:
- Kiểm tra firewall rules
- Kiểm tra SQL Server authentication
- Kiểm tra connection string format

### Lỗi 404 Not Found:
- Kiểm tra routing configuration
- Kiểm tra file `.cshtml` có được copy đầy đủ
- Kiểm tra IIS configuration

---

## Tài Khoản Mặc Định Sau Khi Deploy

Sau khi chạy migration, các tài khoản mặc định sẽ được tạo:

- **Admin:** admin@bonphuong.com / Admin123!
- **User:** user@bonphuong.com / User123!
- **Manager:** manager@bonphuong.com / Manager123!

**⚠️ QUAN TRỌNG:** Đổi mật khẩu ngay sau khi deploy lên production!

---

## Liên Hệ Hỗ Trợ

Nếu gặp vấn đề trong quá trình deploy, vui lòng kiểm tra:
1. Log files trong `App_Data` (nếu có)
2. Event Viewer (cho IIS)
3. Application Insights (cho Azure)
4. Console output trong Visual Studio

