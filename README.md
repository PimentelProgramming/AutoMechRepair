# AutoMechRepair

A simple Windows Forms (.NET 6) application for an auto mechanic repair shop.  
Supports vehicles, parts, users, invoices, and exports. Includes a login form.

---

## Features

- **Login**: Secure access with username/password.
- **Vehicles Tab**: Add, delete, and view vehicles.
- **Parts Tab**: Add, delete, and view parts.
- **Users Tab**: Add or delete users (admin-protected).
- **Invoices Tab**: Create and view customer invoices.
- **Export**: Export vehicles, parts, and invoices to CSV.
- **User Management**: Initial user is `admin`/`admin`.

---

## Getting Started

### Requirements

- Windows 10 or later
- [.NET 6 SDK](https://dotnet.microsoft.com/download) (or later)
- Visual Studio 2022 or later (for building from source)

### Build & Run

1. **Clone this repository**
   ```bash
   git clone https://github.com/PimentelProgramming/AutoMechRepair.git
   cd AutoMechRepair
   ```

2. **Open the solution in Visual Studio**

3. **Build the solution**  
   `Build` > `Build Solution`

4. **Run the app**  
   Press `F5` or start without debugging.

5. **Login**  
   Use the default credentials:
   - **Username:** `admin`
   - **Password:** `admin`

---

## Folder Structure

```
AutoMechRepair/
│   AutoMechRepair.csproj
│   Program.cs
│   LoginForm.cs
│   MainForm.cs
│   DataStore.cs
│
├── Models/
│     Vehicle.cs
│     Part.cs
│     User.cs
│     Invoice.cs
│
├── [Form files for entity editing]
└── README.md
```

---

## Notes

- **Storage**: Data is stored in-memory only. Closing the app clears data.
- **Security**: Passwords are stored in plain text for demo purposes.
- **Extensibility**: Easily extend with persistent storage (database, JSON, etc).
- **Export**: CSV files are created in the app's working directory.

---

## License

MIT

---

## Author

[PimentelProgramming](https://github.com/PimentelProgramming)