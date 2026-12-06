# MAUI Student DataForm

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![MAUI](https://img.shields.io/badge/.NET%20MAUI-10.0.50-512BD4)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)
![Platforms](https://img.shields.io/badge/platforms-Android%20%7C%20iOS%20%7C%20Windows%20%7C%20macOS-lightgrey)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A cross-platform **student registration form** built with **.NET MAUI**. You enter a student's details, pick a letter grade, and the app saves the record to a local **SQLite** database on the device.

> 🎓 Course project for **CIT223: Mobile Application Development**

---

## 📱 Screenshots

| Empty form | Choosing a grade | Filled form | Saved |
|:---:|:---:|:---:|:---:|
| <img src="docs/screenshots/01-empty-form.png" width="200"> | <img src="docs/screenshots/02-grade-picker.png" width="200"> | <img src="docs/screenshots/03-filled-form.png" width="200"> | <img src="docs/screenshots/04-saved.png" width="200"> |

*Running on an Android 16 (API 36) Pixel 7 emulator. The data shown is sample data.*

---

## ✨ Features

- **Data-entry form** with fields for name, last name, email, phone, and address
- **Letter-grade picker** (A, B, C, D, F)
- **Local storage with SQLite**: each record is saved to `Student.db3` in the app's data folder
- **Auto-created table**: the `Student` table is created on first launch if it doesn't exist
- **Save confirmation**: shows **Done** when the record is saved and **error** if it fails
- **Cross-platform**: one C#/XAML codebase builds for Android, iOS, Mac Catalyst, and Windows

---

## 🛠️ Tech Stack

| Technology | Purpose |
|---|---|
| [.NET 10](https://dotnet.microsoft.com/) (LTS) | Runtime and SDK |
| [.NET MAUI](https://learn.microsoft.com/dotnet/maui/) 10.0.50 | Cross-platform UI framework |
| C# & XAML | App logic and UI layout |
| [sqlite-net-pcl](https://github.com/praeclarum/sqlite-net) 1.11.285 | Lightweight SQLite object mapper |

---

## 📂 Project Structure

```
DataForm/
├── DataForm.sln
└── DataForm/
    ├── Classes/
    │   └── Student.cs          # Data model (SQLite table)
    ├── Platforms/              # Platform-specific startup code (Android, iOS, Windows, ...)
    ├── Resources/              # Icons, fonts, splash screen, styles
    ├── App.xaml(.cs)           # Application entry
    ├── AppShell.xaml(.cs)      # Shell navigation
    ├── Constants.cs            # Database file name and path
    ├── MainPage.xaml           # Form UI
    ├── MainPage.xaml.cs        # Save logic
    └── MauiProgram.cs          # App builder and fonts
```

---

## ⚙️ How It Works

**1. The model:** `Student` maps to a SQLite table, with an auto-incrementing `ID` primary key.

```csharp
internal class Student
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    public string Name { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }
    [MaxLength(10)]
    public string Phone { get; set; }
    public string Address { get; set; }
    public string Grade { get; set; }
}
```

**2. The database path:** the database lives in the app's private data folder on every platform.

```csharp
public static string DatabasePath =>
    Path.Combine(FileSystem.AppDataDirectory, "Student.db3");
```

**3. Saving:** when you tap **Save**, the form values become a `Student` object and are inserted into the table (simplified from `MainPage.xaml.cs`).

```csharp
Student student = new Student
{
    Name = nameEntry.Text,
    Lastname = lastnameEntry.Text,
    Email = emailEntry.Text,
    Phone = phoneEntry.Text,
    Address = addressEntry.Text,
    Grade = gradePicker.SelectedItem?.ToString() ?? ""
};

using (SQLiteConnection conn = new SQLiteConnection(Constants.DatabasePath))
{
    conn.CreateTable<Student>();
    int g = conn.Insert(student);
    Lbl1.Text = g == 1 ? "Done" : "error";
}
```

---

## 🚀 Getting Started

### Requirements

- **Visual Studio 2026** with the **.NET Multi-platform App UI development** workload
  (or the .NET 10 SDK with the MAUI workload: `dotnet workload install maui`)
- An **Android emulator** or device (Android 5.0 / API 21 or later)
- For iOS or macOS builds: a Mac with Xcode

### Run in Visual Studio

1. Clone the repository:
   ```bash
   git clone https://github.com/Gakbo/MAUI-Student-DataForm.git
   ```
2. Open `DataForm.sln` in Visual Studio.
3. Choose a target (an Android emulator or **Windows Machine**) and press **F5**.

### Run from the command line

```bash
cd DataForm/DataForm

# Android (with an emulator running)
dotnet build -t:Run -f net10.0-android

# Windows
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```

> 💡 **Emulator tip:** give the Android emulator at least **4 GB of RAM** (Android Device Manager → Edit).
> With only 1 GB, Android 16 images can't keep a stable adb connection, and the app seems to close as soon as it starts.

---

## ✅ Testing

Tested by hand on a **Pixel 7 emulator (Android 16, API 36, x86_64)**:

| Test | Result |
|---|---|
| App launches without crashing | ✅ Passed |
| Text entry in all five fields | ✅ Passed |
| Grade picker opens and selects a value | ✅ Passed |
| Save shows **Done** | ✅ Passed |
| Record stored in `Student.db3` (checked by reading the database) | ✅ Passed |
| Windows build (`net10.0-windows10.0.19041.0`) | ✅ Builds and runs |

---

## 🔮 Possible Improvements

- Validate input: required fields, email format, and a 10-digit phone number
- Add a page that lists, edits, and deletes saved students
- Clear the form after a successful save
- Use async database calls (`SQLiteAsyncConnection`) so the UI never blocks
- Use the MVVM pattern with data binding instead of code-behind

---

## 📚 Course Information

| | |
|---|---|
| **Course** | CIT223: Mobile Application Development |
| **Topic** | Building a data-entry form and saving records to SQLite with .NET MAUI |
| **Author** | [Gakbo](https://github.com/Gakbo) |

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
