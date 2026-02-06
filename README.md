# Digital Library Management (WinForms + SQL Server)

A small database-driven desktop app built with **C# Windows Forms** and **ADO.NET** to practice working with a relational database and a classic **1:N (parent–child)** relationship.

The application connects to a **Digital_Library** SQL Server database (designed separately) and allows managing **Borrowing records** for each **Library Subscriber**.

---

## What this app demonstrates

- Working with a **relational database** you designed (tables, keys, relationships)
- Implementing a **master–detail UI** (parent table → related child records)
- Using **ADO.NET** (`DataSet`, `SqlDataAdapter`, `DataRelation`, `BindingSource`)
- Performing **CRUD operations** with validation to maintain data integrity

---

## Features

### 1) Parent table view
- Displays all **Library_subscribers** records in a grid

### 2) Child table view (filtered by selected parent)
- When a subscriber is selected, the app shows only their related **Borrowings** records

### 3) Manage child records (Borrowings)
- **Add** a borrowing record for the selected subscriber
- **Update** an existing borrowing record
- **Delete** a borrowing record

---

## Database Diagram
<img width="1147" height="762" alt="image" src="https://github.com/user-attachments/assets/41aa5565-e76b-41ce-9954-707d90edce22" />

---

## Validation & data integrity checks

When adding/updating borrowings, the app includes basic real-world constraints:

- Prevents **duplicate borrowings** for the same `(bookID, lsID)` pair
- Ensures **Return Date ≥ Borrow Date**
- Checks existence before **Update/Delete** to avoid silent failures

---

## How it works

On form load:

1. The app loads both tables into a `DataSet`:
   - `Library_subscribers` (parent)
   - `Borrowings` (child)
2. It defines a `DataRelation` between `Library_subscribers.lsID` and `Borrowings.lsID`
3. It binds:
   - Parent grid → `BindingSource` over `Library_subscribers`
   - Child grid → `BindingSource` that depends on the selected parent row

This creates a classic **master–detail** experience: selecting a subscriber updates the borrowings list automatically.

---

## Tech stack

- **C# / .NET (Windows Forms)**
- **SQL Server**
- **ADO.NET**: `SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataSet`
- UI: `DataGridView`, `BindingSource`, `DateTimePicker`

---

## Academic Note

This project was developed as part of the **Databases** course at the Faculty of Mathematics and Computer Science, Babeș-Bolyai University.

The goal of the assignment was to design and implement a complete **relational database** and then build a desktop application that interacts with it using **ADO.NET**. The focus was on understanding how relational structures are mapped and manipulated in real applications.

### Assignment objectives
- Design a relational database with **at least 8 tables**
- Define and implement:
  - at least one **1:N (one-to-many)** relationship
  - at least one **M:N (many-to-many)** relationship
- Implement the database in **SQL Server**
- Build a **C# Windows Forms** application that:
  - displays all records from a parent table
  - displays related child records for a selected parent record
  - allows **adding, updating, and deleting** child records
- Use **ADO.NET** with `DataSet` and `SqlDataAdapter` for data access and binding

This project helped me move beyond theoretical database modeling and understand how relational data, constraints, and relationships are actively used and enforced in application-level code.

---

## Run locally

### Prerequisites
- Windows + Visual Studio (WinForms support)
- SQL Server / SQL Express
- A database named: `Digital_Library`

### Setup
1. Clone the repo
2. Open the solution: `Assignment1Digital_Library.sln`
3. Update the connection string in `Form1.cs`:
   ```csharp
   string connectionString = @"Server=YOUR_SERVER\SQLEXPRESS;Database=Digital_Library;Integrated Security=true;TrustServerCertificate=true;";
   ```
4. Run the project from Visual Studio

---

## Digital Library Form

<img width="1475" height="702" alt="image" src="https://github.com/user-attachments/assets/f52a3162-6cb4-45df-9f62-b427eeab29e3" />


---

## Notes / Improvements (future work)

A few improvements I would add next:

- Move the connection string to *app.config* / environment settings

- Replace *AddWithValue* with strongly typed parameters

- Add proper *SqlDataAdapter.InsertCommand/UpdateCommand/DeleteCommand* + *adapter.Update(ds)*
to fully leverage the DataSet pattern end-to-end

- Add tests by extracting DB operations into a separate data access layer

---

## Author

**Diana Buzescu**  

Computer Science Student | Aspiring Full-Stack Engineer  

[LinkedIn](https://www.linkedin.com/in/diana-buzescu-b02a97290/)
