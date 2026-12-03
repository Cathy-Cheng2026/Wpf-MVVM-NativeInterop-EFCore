markdown
# Engineering Simulation Viewer (WPF + MVVM + Native Interop + EF Core)

A **.NET 10 WPF** desktop application demonstrating clean **MVVM** architecture, **native C++/Fortran DLL interoperability (`P/Invoke`)**, asynchronous background execution (`Task.Run`), and **Entity Framework Core** persistence.

> **[Optional: Drag and drop a screenshot of your running WPF app right here when editing on GitHub]**

---

## Key Architecture & Features

* **Strict MVVM Separation (`ViewModels.cs`, `Commands.cs`, `StatusBadge.cs`):**
  * Clean separation between XAML UI and presentation logic using `INotifyPropertyChanged`, `ICommand`, and data-bound status indicators.
* **Non-Blocking Native Interop (`Interop.cs`, `Services.cs`):**
  * Marshals parameters and outputs (**Iterations**, **Peak Stress (MPa)**, **Final Temp (°C)**) between managed C# and native C++/Fortran routines via `P/Invoke`.
  * Executes compute-heavy simulation runs off the WPF UI thread using `async`/`await` and `Task.Run` so the interface stays responsive.
* **Entity Framework Core & LINQ Persistence (`Data.cs`):**
  * Automatically creates and initializes a local **SQLite** database on startup.
  * Uses `AsNoTracking()` and `OrderByDescending()` for fast, read-only `DataGrid` history queries, and `SaveChangesAsync()` for asynchronous writes.
  * Architected around a provider-agnostic `DbContext`, allowing a seamless switch from **SQLite** to **SQL Server** by changing only the database provider configuration.

---

## Project Structure

```text
WpfApp_CSharp/
├── Desktop/
│   ├── Commands.cs      # Reusable ICommand implementation for MVVM actions
│   ├── Data.cs          # EF Core DbContext, entities, and SQLite configuration
│   ├── Interop.cs       # P/Invoke declarations for native C++/Fortran routines
│   ├── Services.cs      # Asynchronous simulation & data access orchestration
│   ├── StatusBadge.cs   # UI state and status badge models/converters
│   └── ViewModels.cs    # MainWindowViewModel with observable properties & history binding
├── App.xaml             # Application startup and resource definitions
└── MainWindow.xaml      # WPF DataGrid, input controls, and status UI
```

---

## Tech Stack

* **Framework & Language:** C#, .NET 10 (`net10.0-windows`), WPF / XAML
* **Design Pattern:** Model-View-ViewModel (MVVM)
* **Data Access:** Entity Framework Core 10, SQLite (SQL Server ready), LINQ
* **Concurrency & Native:** `async`/`await`, `Task.Run`, `P/Invoke`

---

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com
   ```
2. **Open & Run:**
   * Open `WpfApp_CSharp.slnx` in **Visual Studio 2022/2026** (with the *.NET desktop development* workload installed).
   * Press **F5** to build and run. The local SQLite database is generated automatically on first launch.