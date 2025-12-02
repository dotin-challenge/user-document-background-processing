# User Management System with Hangfire & SQL Server

## 📌 Overview
این پروژه یک سامانه مدیریت کاربران است که با استفاده از **ASP.NET Core 8** و **Hangfire** طراحی شده است.  
کاربران هنگام ثبت‌نام یک فایل مدرک آپلود می‌کنند و سیستم وظایف پس‌زمینه (Background Jobs) را مدیریت می‌کند بدون اینکه API اصلی بلاک شود.

---

## 🚀 Features
- **ثبت‌نام سریع کاربر** با پاسخ فوری (`201 Created`)
- **Job خوش‌آمدگویی** بلافاصله پس از ثبت‌نام
- **Job پردازش فایل** با تأخیر ۳۰ ثانیه (تبدیل به PDF شبیه‌سازی‌شده)
- **Job پیام تکمیلی** پس از پایان پردازش
- **Job پاکسازی شبانه** رأس ۰۰:۰۰ هر روز
- **سیاست Retry استاندارد**:
  - تلاش اول → فوری
  - تلاش دوم → ۵ دقیقه بعد
  - تلاش سوم → ۱۰ دقیقه بعد
- **معماری تمیز و ماژولار** با لایه‌های Domain, Application, Infrastructure, Api

---

## 🏗️ Architecture

UserManagement/
├─ Api/
│  ├─ Controllers/
│  │  └─ UsersController.cs
│  ├─ Program.cs
│  └─ appsettings.json
│  └─ DTOs/
│     └─ RegisterUserRequest.cs
├─ Application/
│  ├─ Services/
│  │  ├─ UserService.cs
│  │  └─ FileService.cs
│  └─ Jobs/
│     ├─ WelcomeJob.cs
│     ├─ ProcessFileJob.cs
│     ├─ CompletionJob.cs
│     └─ NightlyCleanupJob.cs
├─ Domain/
│  ├─ Models/
│  │  ├─ User.cs
│  │  └─ UserDocument.cs
└─ Infrastructure/
   ├─ Repositories/
   │  ├─ IUserRepository.cs
   │  ├─ IFileRepository.cs
   │  ├─ InMemoryUserRepository.cs
   │  └─ FileSystemRepository.cs
   └─ Hangfire/
      └─ RetryPolicy.cs

- **Domain:** مدل‌های خالص (User, UserDocument) بدون وابستگی به ASP.NET
- **Application:** سرویس‌ها و Jobها (Welcome, ProcessFile, Completion, Cleanup)
- **Infrastructure:** Repositoryها و پیکربندی Hangfire
- **Api:** Endpointهای وب و ورودی/خروجی (DTOها با IFormFile)

---

## ⚙️ Technologies
- **ASP.NET Core 8**
- **Hangfire** (Background Jobs)
- **SQL Server** (Hangfire Storage)
- **Swagger** (API Documentation)

---

## 📄 API Endpoints
### Register User

POST /api/users/register Content-Type: multipart/form-data


**Request:**
- `FullName` (string)
- `Email` (string)
- `Document` (file)

**Response:**
```json
{
  "userId": "a1f9c570-0f3b-4d7d-9c35-0a0c12345678",
  "status": "Registered",
  "message": "ثبت‌نام با موفقیت انجام شد."
}

GET /api/users/{id}

⏱️ Timeline Example
T0: ثبت‌نام → پاسخ فوری

T0 + 0s: ارسال پیام خوش‌آمدگویی

T0 + 30s: پردازش فایل و ساخت PDF

T0 + ~40s: ارسال پیام تکمیلی

00:00 هر روز: اجرای Job پاکسازی شبانه

🔄 Retry Policy
تلاش ۱ → فوری

تلاش ۲ → ۵ دقیقه بعد

تلاش ۳ → ۱۰ دقیقه بعد

پس از شکست همه تلاش‌ها → وضعیت Failed و ذخیره خطا در لاگ

🛠️ Setup & Run
1.Clone Repository

git clone https://github.com/your-repo/UserManagement.git
cd UserManagement

2.Configure SQL Server Connection
 در فایل appsettings.json:

{
  "ConnectionStrings": {
    "HangfireConnection": "Server=.;Database=HangfireDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
  }
}

3.Run Application
dotnet run --project Api/UserManagement.Api.csproj

4.Access Swagger
http://localhost:5000/swagger

5.Access Hangfire Dashboard
http://localhost:5000/jobs

👨‍💻 Authors
Developed by: shahram afshar

Powered by: ASP.NET Core + Hangfire


---

این فایل README.md همه توضیحات پروژه را یکجا دارد: معماری، نحوه اجرا، API، Retry، Timeline، بهبودها و چک‌لیست انتشار.  

می‌خواهی من همین فایل را به صورت **نسخه انگلیسی** هم آماده کنم تا برای تیم‌های بین‌المللی قابل استفاده باشد؟
