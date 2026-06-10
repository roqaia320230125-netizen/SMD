# School Management System

A comprehensive web-based School Management System built with ASP.NET that streamlines administrative tasks and student management operations.

## 📋 Table of Contents
- [Features](#features)
- [Technologies](#technologies)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Project Structure](#project-structure)
- [Usage](#usage)
- [Key Modules](#key-modules)
- [Database](#database)
- [Contributing](#contributing)
- [License](#license)
- [Contact](#contact)

## ✨ Features

- **Admin Dashboard** - Centralized administrative control panel
- **Student Management** - Add, edit, and manage student records
- **Teacher Management** - Manage teacher profiles and information
- **Class Management** - Create and manage classes
- **Subject Management** - Assign and manage subjects
- **Teacher-Subject Assignment** - Link teachers to subjects
- **Class Fees Management** - Track and manage class fees
- **Master Pages** - Responsive admin interface with Bootstrap styling
- **Responsive Design** - Mobile-friendly UI using Bootstrap

## 🛠️ Technologies

- **Backend**: ASP.NET (C#)
- **Frontend**: ASP.NET Web Forms, HTML5, CSS3, JavaScript
- **UI Framework**: Bootstrap 4
- **Database**: SQL Server (or your configured database)
- **Server**: IIS (Internet Information Services)
- **Package Manager**: NuGet

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

- [Visual Studio 2019+](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [.NET Framework 4.7.2+](https://dotnet.microsoft.com/download/dotnet-framework)
- [SQL Server 2017+](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [IIS](https://www.iis.net/) (for deployment)
- [Git](https://git-scm.com/)

## 🚀 Installation

### 1. Clone the Repository
```bash
git clone https://github.com/your-username/School-Management-System.git
cd "School Management System"
```

### 2. Open in Visual Studio
- Open Visual Studio
- Go to `File` → `Open` → `Project/Solution`
- Navigate to `School Management System.csproj`

### 3. Restore NuGet Packages
```bash
nuget restore "School Management System.sln"
```
Or in Visual Studio:
- Right-click on Solution → `Restore NuGet Packages`

### 4. Configure Database
- Update connection string in `Web.config`:
```xml
<connectionStrings>
    <add name="SchoolDBConnection" 
         connectionString="Server=YOUR_SERVER;Database=SchoolDB;User Id=sa;Password=YOUR_PASSWORD;" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 5. Build and Run
- Press `Ctrl+Shift+B` to build
- Press `F5` to run the application
- Application will open at `http://localhost/SchoolManagementSystem`

## 📁 Project Structure

```
School Management System/
├── Admin/                    # Admin panel pages
│   ├── AdminHome.aspx       # Admin dashboard
│   ├── Student.aspx         # Student management
│   ├── Teacher.aspx         # Teacher management
│   ├── AddClass.aspx        # Class management
│   ├── Subject.aspx         # Subject management
│   ├── TeacherSubject.aspx  # Teacher-subject assignment
│   ├── ClassFees.aspx       # Class fees management
│   └── Admin.Master         # Master page for admin
├── Models/                   # Business logic and models
│   └── CommonFn.cs          # Common functions
├── Content/                  # CSS stylesheets
│   ├── bootstrap.min.css
│   └── styles.css           # Custom styles
├── Scripts/                  # JavaScript files
│   ├── bootstrap.js
│   ├── jquery-3.0.0.js
│   └── popper.js
├── Image/                    # Image assets
├── App_Data/                # Application data (local database files)
├── Web.config               # Configuration file
├── Global.asax              # Application settings
└── packages.config          # NuGet dependencies
```

## 🎯 Usage

### Admin Login
1. Navigate to the Admin section
2. Enter credentials
3. Access the admin dashboard

### Managing Students
1. Go to **Admin** → **Student Management**
2. Click **Add New Student**
3. Fill in student details
4. Save and view in the student list

### Managing Teachers
1. Go to **Admin** → **Teacher Management**
2. Add new teacher with required information
3. Assign subjects to teachers

### Managing Classes
1. Go to **Admin** → **Add Class**
2. Create new class with details
3. Manage class information

### Managing Fees
1. Go to **Admin** → **Class Fees**
2. Set fee structure for each class
3. Track fee payments

## 🔑 Key Modules

| Module | Description | Status |
|--------|-------------|--------|
| Admin Dashboard | Main control panel | ✅ Active |
| Student Management | CRUD operations for students | ✅ Active |
| Teacher Management | CRUD operations for teachers | ✅ Active |
| Class Management | Create and manage classes | ✅ Active |
| Subject Management | Subject assignment | ✅ Active |
| Teacher-Subject Link | Map teachers to subjects | ✅ Active |
| Fees Management | Track class fees | ✅ Active |
| Reporting | Generate reports | 🔄 In Development |
| Attendance | Track attendance | 🔄 Coming Soon |

## 🗄️ Database

### Database Schema
The system uses the following main tables:
- **Students** - Student information
- **Teachers** - Teacher information
- **Classes** - Class details
- **Subjects** - Subject information
- **TeacherSubjects** - Teacher-subject mapping
- **ClassFees** - Fee information
- **Users** - Admin users

### Connection String
Configure your database connection in `Web.config`:
```xml
<connectionStrings>
    <add name="SchoolConnection" connectionString="YOUR_CONNECTION_STRING" />
</connectionStrings>
```

## 🤝 Contributing

Contributions are welcome! Here's how to contribute:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📧 Contact

**Author**: Roqaia  
**Email**: roqaia.320230125@ejust.edu.eg  
**GitHub**: [@your-username](https://github.com/your-username)

---

**Last Updated**: June 2026  
**Version**: 1.0.0

---

## 🐛 Known Issues & Fixes

- Ensure IIS is properly configured for ASP.NET
- Check that SQL Server is running before launching the application
- Clear browser cache if changes don't appear

## 📚 Additional Resources

- [ASP.NET Documentation](https://docs.microsoft.com/en-us/aspnet/)
- [Bootstrap Documentation](https://getbootstrap.com/docs/)
- [SQL Server Documentation](https://docs.microsoft.com/en-us/sql/)

## ⭐ Support

If you found this project helpful, please give it a ⭐ on GitHub!
