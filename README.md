# 📚 Library Management System

![C#](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=csharp)
![.NET](https://img.shields.io/badge/Platform-.NET-512BD4?style=flat&logo=dotnet)
![OOP](https://img.shields.io/badge/Paradigm-OOP-blue?style=flat)
![Console App](https://img.shields.io/badge/Type-Console%20Application-lightgrey?style=flat)

---

## 📋 Description

**Library Management System** is a C# console application that simulates the core operations of a library. It allows librarians to manage books, members, borrowing, and returns — all from a simple interactive menu.

The project is built entirely using **Object-Oriented Programming (OOP)** principles, making it a great example of how real-world systems can be modeled using classes, inheritance, abstraction, interfaces, and operator overloading.

---

## ✨ Features

- 📖 Add and display books with detailed information
- 👤 Register two types of members: **Students** and **Teachers**
- 🔄 Borrow and return books with availability tracking
- 💰 Automatic **late fine calculation** when returning overdue books
- 📊 View full **transaction history** (borrows and returns)
- ⚖️ **Compare members** based on the number of borrowed books
- 📏 Display each member's **borrowing limit**
- 🔢 Track **total borrowed books** across the entire library

---

## 🛠️ Technologies Used

| Technology | Details |
|------------|---------|
| Language | C# |
| Platform | .NET (Console Application) |
| IDE | Visual Studio |
| Paradigm | Object-Oriented Programming (OOP) |

---

## 🧱 OOP Concepts Applied

### 1. Classes & Objects
- `Book` — represents a book with properties and a display method
- `Transaction` — records each borrow/return event
- `Library` — the central manager of all books, members, and transactions

### 2. Abstract Classes & Inheritance
- `Member` (abstract) — defines shared member behavior and an abstract method `GetMaxBorrowLimit()`
- `StudentMember` — extends `Member` with a borrow limit of **3 books**
- `TeacherMember` — extends `Member` with a borrow limit of **5 books**

### 3. Interface
- `IFineCalculator` — defines the contract `CalculateFine(int daysLate)` for fine calculation logic

### 4. Encapsulation
- All class properties use access modifiers to protect internal data
- Methods expose only what is necessary

### 5. Operator Overloading
- `>` and `<` — compare two members based on their number of borrowed books
- `+` — combines or accumulates member borrowing data

### 6. Enum
- `TransactionType` — defines two values: `Borrow` and `Return`

### 7. Static Members
- `Library.TotalBorrowedBooks` — a static property shared across all library instances

---

## 📁 Project Structure

```
Library Management System/
│
├── Book.cs                  # Book model with properties and Display() method
├── IFineCalculator.cs       # Interface for fine calculation
├── Library.cs               # Core library logic and management
├── Member.cs                # Abstract base class for members
├── StudentMember.cs         # Derived class (max 3 books)
├── TeacherMember.cs         # Derived class (max 5 books)
├── Transaction.cs           # Transaction model with Borrow/Return enum
└── Program.cs               # Entry point & console menu

## ▶️ How to Run the Project

### Prerequisites
- [Visual Studio](https://visualstudio.microsoft.com/) (2019 or later recommended)
- [.NET SDK](https://dotnet.microsoft.com/download) installed

### Steps

1. **Clone the repository:**
   ```bash
   git clone https://github.com/your-username/library-management-system.git
   ```

2. **Open the project:**
   - Launch Visual Studio
   - Go to `File` → `Open` → `Project/Solution`
   - Select the `.sln` file

3. **Build the project:**
   - Press `Ctrl + Shift + B` or go to `Build` → `Build Solution`

4. **Run the application:**
   - Press `F5` or click the ▶️ **Start** button
   - The console menu will appear

---

## 🖥️ Example Usage

```
===== Library Management System =====

1. Borrow a Book
2. Return a Book
3. View All Transactions
4. Compare Members
5. Display Borrow Limits
0. Exit

Enter your choice: 1

Enter Member ID: 101
Enter Book ID: 5

✅ Book "Clean Code" has been borrowed by Ali Hassan.
Total Borrowed Books in Library: 3
```

```
Enter your choice: 2

Enter Member ID: 101
Enter Book ID: 5
Enter days late: 4

💰 Late Fine: $8.00
✅ Book "Clean Code" has been returned successfully.
```

```
Enter your choice: 3

===== Transaction History =====
ID   | Book Title     | Member Name  | Date       | Type
-----|----------------|--------------|------------|--------
1    | Clean Code     | Ali Hassan   | 2025-06-01 | Borrow
2    | Clean Code     | Ali Hassan   | 2025-06-10 | Return
```

---

## 📌 Class Overview

### `Book`
| Property / Method | Description |
|-------------------|-------------|
| `Id` | Unique book identifier |
| `Title` | Title of the book |
| `Author` | Author's name |
| `Price` | Book price |
| `IsBorrowed` | Whether the book is currently borrowed |
| `Display()` | Prints book details to the console |

### `Member` (Abstract)
| Property / Method | Description |
|-------------------|-------------|
| `Id` | Member ID |
| `Name` | Member's full name |
| `Phone` | Contact number |
| `BorrowedBooks` | Array of currently borrowed books |
| `BorrowIndex` | Tracks the next available slot in the array |
| `BorrowBook(Book)` | Borrows a book if limit not reached |
| `ReturnBook(Book)` | Returns a previously borrowed book |
| `GetMaxBorrowLimit()` | Abstract — defined by subclasses |

### `Library`
| Property / Method | Description |
|-------------------|-------------|
| `TotalBorrowedBooks` | Static count of all borrowed books |
| `AddBook()` | Adds a book to the library |
| `AddMember()` | Registers a new member |
| `BorrowBook()` | Processes a borrow request |
| `ReturnBook()` | Processes a return with fine calculation |
| `PrintTransactions()` | Displays all transaction records |

---

## 👨‍💻 Author

> Developed as a C# OOP learning project.  
> Feel free to fork, explore, and build upon it!

---

## 📄 License

This project is open-source and available under the [MIT License](LICENSE).
