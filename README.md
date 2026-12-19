<h1 align="center">📚 Programming Advices Courses</h1>

<p align="center">
  Notes, examples, solved problems and small projects from the <a href="https://programmingadvices.com">Programming Advices</a> learning path, in the order of the courses.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%2B%2B-00599C?style=for-the-badge&logo=cplusplus&logoColor=white" alt="C++">
  <img src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/SQL%20Server-T--SQL-CC2927?style=for-the-badge" alt="SQL Server">
  <img src="https://img.shields.io/badge/Data-ADO.NET-5C2D91?style=for-the-badge" alt="ADO.NET">
</p>

---

## 💡 The idea

The path starts with how a computer stores numbers, then builds the skills step by step: solving problems, object-oriented programming, data structures, databases, and at the end a C# application that reads and writes its data in SQL Server.

The number of each folder is the number of the course, so the folders can be read from top to bottom.

## 🗺️ The path

```mermaid
flowchart LR
    A[Foundations] --> B[Algorithms and<br/>problem solving]
    B --> C[OOP]
    C --> D[Data structures]
    D --> E[C# applications]
    E --> F[SQL Server]
    F --> G[ADO.NET]
    G --> H[T-SQL]
```

## 🧩 Programming basics and problem solving

| Folder | What it covers | Code |
|---|---|---|
| [01 - Foundations Level 1](01%20-%20Foundations%20Level%201) | Binary, octal and hex systems, bytes, variables, networking, programming languages | Notes |
| [02 - Algorithms Level 1](02%20-%20Algorithms%20Level%201) | First algorithms: areas, averages, grades, factorial, loans, ATM PIN | C# |
| [03 - CPP Level 1](03%20-%20CPP%20Level%201) | Input and output, operators, functions, structures, enums, conditions and loops | C# |
| [04 - Problem Solving Part 1](04%20-%20Problem%20Solving%20Part%201) | Problems 1 to 49, each with its question and its solution | C++ |
| [05 - Problem Solving Part 2](05%20-%20Problem%20Solving%20Part%202) | Problems 1 to 50 | C++ |
| [06 - CPP Level 2](06%20-%20CPP%20Level%202) | Recursion, 2D arrays, lists, pointers and references, files, date and time | C# |
| [07 - Problem Solving Part 3](07%20-%20Problem%20Solving%20Part%203) | Problems 1 to 51 | C++ |
| [08 - Problem Solving Part 4 - Date Library](08%20-%20Problem%20Solving%20Part%204%20-%20Date%20Library) | Problems 2 to 64, which together build a full date library | C++ |

## 🧱 OOP and data structures

| Folder | What it covers | Code |
|---|---|---|
| [10 - OOP Concepts](10%20-%20OOP%20Concepts) | Classes, properties, constructors, inheritance, overriding, interfaces, nested classes | C# |
| [12 - Data Structures Level 1](12%20-%20Data%20Structures%20Level%201) | Stack, queue, singly and doubly linked lists | C# |
| [13 - Data Structures Projects](13%20-%20Data%20Structures%20Projects) | Stack and queue built on a linked list and on a dynamic array, undo and redo, a queue line system | C++ |
| [14 - CSharp Windows Forms Projects](14%20-%20CSharp%20Windows%20Forms%20Projects) | Two desktop projects: Tic Tac Toe and a pizza order screen | C# |
| [16 - OOP in CSharp](16%20-%20OOP%20in%20CSharp) | One small project for each topic: constructors, static classes, inheritance, abstract classes, interfaces, composition | C# |

## 🗄️ Databases

| Folder | What it covers | Code |
|---|---|---|
| [15 - SQL Concepts and Practice](15%20-%20SQL%20Concepts%20and%20Practice) | SELECT, WHERE, ORDER BY, GROUP BY, HAVING, joins, UNION, CASE | SQL |
| [17 - SQL Query Problems](17%20-%20SQL%20Query%20Problems) | Query problems 1 to 54 on a vehicles database and an employees table that references itself | SQL |
| [18 - ADO.NET](18%20-%20ADO.NET) | Read, insert, update and delete from C#, then a 3-tier contacts application (console and Windows Forms) | C# |
| [21 - T-SQL](21%20-%20T-SQL) | Variables, IF, CASE, loops, functions, CTEs, stored procedures, triggers, error handling | SQL |

## 🎮 Extra practice

| Folder | What it covers | Code |
|---|---|---|
| [CPP Small Projects](CPP%20Small%20Projects) | ATM system, math game, rock paper scissors, Tic Tac Toe | C++ |
| [CPP String and List Problems](CPP%20String%20and%20List%20Problems) | Longest word, missing letter, duplicate words and more | C++ |

## ▶️ How to open the code

- **Folders with a `.sln` file:** open it in Visual Studio and press **F5**.
- **Single `.cs`, `.cpp` and `.sql` files:** one lesson or one problem in each file. Read them here, or copy the code into an empty project or a query window.
