# I. Giới thiệu
- SpendWise là Web App hỗ trợ quản lý chi tiêu cá nhân được xây dựng trên nền tảng ASP.NET Core.
- SpendWise cho phép người sử dụng quản lý thu chi, phân loại giao dịch, đề ra ngân sách chi tiêu, xem báo cáo chi tiêu dưới dạng biểu đồ trực quan.

# II. Tech Stack
|Thành phần|Công nghệ sử dụng|
|:---|:---|
|Frontend|Blazor Web App (Interactive Server)|
|Backend|ASP.NET Core|
|ORM|Gói NuGET: Entity Framework Core|
|Database|SQLite|
|Tính toán thống kê|Julia|
|Biểu đồ|Chart.js|

# III. Tính năng
### 1. Quản lý tài khoản
- Đăng ký tài khoản mới bằng tên đăng nhập và mật khẩu.
- Đăng nhập và đăng xuất khỏi hệ thống.
- Kiểm tra tính hợp lệ của thông tin đăng ký và đăng nhập.
- Đảm bảo mỗi tài khoản chỉ truy cập được dữ liệu tài chính của chính mình.
### 2. Dashboard
- Hiển thị tổng thu nhập, tổng chi tiêu và số dư hiện tại.
- Trực quan hóa xu hướng thu nhập và chi tiêu theo tháng.
- Hiển thị tỷ lệ chi tiêu theo từng danh mục.
- Hiển thị danh sách giao dịch gần đây.
### 3. Quản lý giao dịch
- Thêm, xem, chỉnh sửa và xóa giao dịch.
- Phân biệt giao dịch thu nhập và chi tiêu.
- Tìm kiếm giao dịch theo tên.
- Lọc giao dịch theo loại, danh mục và khoảng thời gian.
### 4. Quản lý danh mục
- Thêm, xem, chỉnh sửa và xóa danh mục.
- Phân loại danh mục thành Thu nhập và Chi tiêu.
- Quản lý danh mục riêng cho từng tài khoản.
### 5. Quản lý ngân sách
- Thiết lập ngân sách hàng tháng cho từng danh mục chi tiêu.
- Theo dõi số tiền đã chi so với ngân sách.
- Hiển thị tỷ lệ sử dụng ngân sách.
### 6. Phân tích tài chính
- Tính toán tổng thu nhập, tổng chi tiêu và số dư.
- Phân tích cơ cấu chi tiêu theo danh mục.
- Thống kê xu hướng thu nhập và chi tiêu theo tháng.
- Trực quan hóa kết quả phân tích bằng biểu đồ.

# IV. Kiến trúc hệ thống

# V. Cơ cấu thư mục
```
SpendWise/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── assets/
│
├── Components/
│   ├── Layout/
│   └── Pages/
│
├── Backend/
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   └── Models/
│       ├── DTOs/
│       └── Entities/
│
├── Infrastructure/
│   ├── Storage/
│   ├── AppDBContext.cs
│   └── Migrations/
│
├── Program.cs
└── appsettings.json
```

# VI. Thiết kế CSDL

# VII. Yêu cầu

# VIII. Hướng dẫn cài đặt