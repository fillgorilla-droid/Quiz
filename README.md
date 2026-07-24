# Quiz Application

A console-based Quiz Application built with **C# (.NET 10)**.

The application allows users to register, log in, take quizzes, save their results, and compete in a leaderboard.

## Features

### User System

* User registration
* User login and authentication
* Password validation
* Birth date validation
* Change password
* Update user information
* User data storage using JSON files

### Quiz System

Supported quiz categories:

* Mathematics
* History
* Biology
* Geography
* Mixed Quiz

Features:

* Multiple choice questions
* Random question selection
* Answer validation
* Score calculation
* Different quiz types

### Leaderboard

* Saves user results
* Displays Top 20 players
* Sorts users by best score
* Tracks the highest achievements

### Data Storage

The application uses JSON files to store data:

* Users
* Quiz questions
* Scores
* Results

Example files:

```
Users.json
Score.json
Test.json
Quizzes/
```

### Logging

The project uses **Serilog** for application logging.

Logs include:

* Application start
* User actions
* Errors
* Important events

Example:

```
2026-07-24 21:00:00 [Information] Program Started
```

## Technologies

* C#
* .NET 10
* JSON Serialization
* LINQ
* Serilog
* Object-Oriented Programming (OOP)

## Project Structure

```
ConsoleApp2
│
├── Models
│   ├── User.cs
│   ├── Question.cs
│   └── Quiz.cs
│
├── Managers
│   └── FileManager.cs
│
├── Quizzes
│   ├── MathQuestions.cs
│   ├── HistoryQuestions.cs
│   └── BiologyQuestions.cs
│
├── Logs
│
└── Program.cs
```

## How to Run

Clone the repository:

```bash
git clone https://github.com/username/QuizApplication.git
```

Open the project:

```
ConsoleApp2.sln
```

Run the application:

```bash
dotnet run
```

## Application Menu Example

```
========================
        QUIZ APP
========================

1. Register
2. Login
3. Start Quiz
4. Leaderboard
5. Settings
6. Exit
```

## Future Improvements

* Add database support (SQL Server)
* Create a graphical interface using WPF or MAUI
* Add more quiz categories
* Add multiplayer mode
* Add administrator panel

## Author

Aydin Mutallimov
