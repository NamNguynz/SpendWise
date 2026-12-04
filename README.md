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

## 1. Tổng quan
- CSDL: **SQLite**, truy cập qua **EF Core** (`AppDBContext : IdentityDbContext<AppUserEntity>`).
- Xác thực dùng **ASP.NET Core Identity**, nên ngoài các bảng nghiệp vụ còn có các bảng Identity mặc định (`AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserRoles`, `AspNetUserTokens`, `AspNetRoleClaims`).
- Mọi dữ liệu nghiệp vụ đều gắn với `UserId` (TEXT, khóa ngoại tới `AspNetUsers.Id`) để tách dữ liệu theo tài khoản.
- Khóa chính của bảng nghiệp vụ dùng `INTEGER` tự tăng.

## 2. Sơ đồ quan hệ
```
AspNetUsers (1) ──────< (N) Categories
     │                        │
     │                        ├──< (N) Transactions
     │                        └──< (N) Budgets
     │
     ├───────────────< (N) Transactions
     └───────────────< (N) Budgets
```

## 3. Chi tiết bảng

### 3.1. `AspNetUsers` (Entity: `AppUserEntity : IdentityUser`)
Bảng người dùng do Identity quản lý, mở rộng thêm `FullName`.

| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | TEXT | PK | Mã người dùng (Identity) |
| `UserName` | TEXT(256) | NOT NULL | Tên đăng nhập |
| `NormalizedUserName` | TEXT(256) | UNIQUE INDEX (`UserNameIndex`) | Tên đăng nhập chuẩn hóa |
| `Email` | TEXT(256) | NULL | Email |
| `NormalizedEmail` | TEXT(256) | INDEX (`EmailIndex`) | Email chuẩn hóa |
| `PasswordHash` | TEXT | NOT NULL | Mật khẩu đã băm |
| `FullName` | TEXT(100) | NULL | Họ tên hiển thị |
| `EmailConfirmed` | INTEGER (bool) | NOT NULL | Đã xác nhận email |
| `PhoneNumber` | TEXT | NULL | Số điện thoại |
| `PhoneNumberConfirmed` | INTEGER (bool) | NOT NULL | Đã xác nhận SĐT |
| `TwoFactorEnabled` | INTEGER (bool) | NOT NULL | Bật 2FA |
| `LockoutEnd` | TEXT | NULL | Thời điểm hết khóa |
| `LockoutEnabled` | INTEGER (bool) | NOT NULL | Cho phép khóa tài khoản |
| `AccessFailedCount` | INTEGER | NOT NULL | Số lần đăng nhập sai |
| `SecurityStamp` / `ConcurrencyStamp` | TEXT | NULL | Dấu bảo mật / đồng bộ |

> Các bảng Identity còn lại (`AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`) dùng schema mặc định của ASP.NET Core Identity.

### 3.2. `Categories` (Entity: `CategoryEntity`)
Danh mục thu/chi, tách riêng theo từng tài khoản.

| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INTEGER | PK, AUTOINCREMENT | Mã danh mục |
| `UserId` | TEXT | FK → `AspNetUsers.Id`, NOT NULL, ON DELETE CASCADE | Chủ sở hữu |
| `Name` | TEXT(100) | NOT NULL | Tên danh mục |
| `Type` | INTEGER | NOT NULL | Enum `CategoryType`: `0 = Income`, `1 = Expense` |

- **INDEX** (`UserId`).

### 3.3. `Transactions` (Entity: `TransactionEntity`)
Giao dịch thu/chi của người dùng.

| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INTEGER | PK, AUTOINCREMENT | Mã giao dịch |
| `UserId` | TEXT | FK → `AspNetUsers.Id`, NOT NULL, ON DELETE CASCADE | Chủ sở hữu |
| `CategoryId` | INTEGER | FK → `Categories.Id`, NOT NULL, ON DELETE RESTRICT | Danh mục |
| `Title` | TEXT(100) | NOT NULL | Tên giao dịch |
| `Amount` | TEXT (decimal) | NOT NULL | Số tiền |
| `Date` | TEXT (DateTime) | NOT NULL | Ngày phát sinh |
| `Description` | TEXT(500) | NOT NULL | Mô tả giao dịch |

- **INDEX** (`UserId`), (`CategoryId`).

### 3.4. `Budgets` (Entity: `BudgetEntity`)
Ngân sách tháng cho từng danh mục.

| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INTEGER | PK, AUTOINCREMENT | Mã ngân sách |
| `UserId` | TEXT | FK → `AspNetUsers.Id`, NOT NULL, ON DELETE CASCADE | Chủ sở hữu |
| `CategoryId` | INTEGER | FK → `Categories.Id`, NOT NULL, ON DELETE RESTRICT | Danh mục |
| `Month` | INTEGER | NOT NULL | Tháng áp dụng |
| `Year` | INTEGER | NOT NULL | Năm áp dụng |
| `LimitAmount` | TEXT (decimal) | NOT NULL | Hạn mức |

- **INDEX** (`UserId`), (`CategoryId`).

## 4. Quan hệ & ràng buộc xóa (theo `AppDBContext`)
- `AppUserEntity` 1–N `CategoryEntity` (`UserId`, **Cascade**).
- `AppUserEntity` 1–N `TransactionEntity` (`UserId`, **Cascade**).
- `AppUserEntity` 1–N `BudgetEntity` (`UserId`, **Cascade**).
- `CategoryEntity` 1–N `TransactionEntity` (`CategoryId`, **Restrict**) — không xóa danh mục khi còn giao dịch.
- `CategoryEntity` 1–N `BudgetEntity` (`CategoryId`, **Restrict**) — không xóa danh mục khi còn ngân sách.

# VII. Yêu cầu

# VIII. Hướng dẫn cài đặt