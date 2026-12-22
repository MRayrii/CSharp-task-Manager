# C# Student Information System

A console-based student information system built with C# and .NET 8.

## Features
- Add and delete student records
- List students and their departments
- Add grades between 0 and 100
- Calculate each student's grade average
- Display pass/fail status (passing average: 50)
- Search students by name or department
- Persist records in a local JSON file

## Technologies
- C#
- .NET 8
- Object-Oriented Programming
- LINQ
- System.Text.Json

## Run
Install the .NET 8 SDK, then run:

```bash
dotnet run --project StudentInformationSystem/StudentInformationSystem.csproj
```

## Project Structure
```text
CSharp-Student-Information-System/
├── README.md
└── StudentInformationSystem/
    ├── StudentInformationSystem.csproj
    ├── Program.cs
    ├── Student.cs
    └── StudentManager.cs
```

## Learning Goals
This project demonstrates classes, collections, LINQ queries, input validation, nullable values, and JSON file persistence.
