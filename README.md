# Welcome2CIL

A demonstration project showcasing the power and flexibility of the Common Intermediate Language (CIL) in the .NET ecosystem. 
Can read full article of this demonstration in here https://medium.com/crag-team/2b4e8d4348f1

## 🎯 Overview

This project demonstrates how different .NET languages can seamlessly interoperate through the Common Intermediate Language (CIL). It shows how C#, F#, and Visual Basic.NET can work together in a single solution, with classes inheriting from each other across language boundaries.

## 🏗️ Project Structure

The solution consists of three projects, each written in a different .NET language:

```
Welcome2CIL/
├── Welcome2CIL/                    # C# Console Application
│   ├── Program.cs                  # Entry point
│   └── DerivedPerson.cs            # C# class inheriting from F#
├── Welcome2CIL.FSharp/             # F# Class Library
│   └── PersonWithJob.fs            # F# class inheriting from VB.NET
└── Welcome2CIL.VisualBasic/        # VB.NET Class Library
    └── Person.vb                   # Base VB.NET class
```

## 🔗 Language Interoperability Chain

This project demonstrates a three-language inheritance chain:

1. **Visual Basic.NET** → `Person` class (base class)
   - Properties: `Name`, `Email`

2. **F#** → `PersonWithJob` class (inherits from VB.NET `Person`)
   - Adds property: `Job`

3. **C#** → `DerivedPerson` class (inherits from F# `PersonWithJob`)
   - Entry point that uses all inherited properties

## 🚀 How It Works

### The Magic of CIL

When .NET languages are compiled, they all compile to the same Common Intermediate Language (CIL)

### Code Flow

1. The VB.NET `Person` class defines basic properties
2. The F# `PersonWithJob` class extends `Person` with additional functionality
3. The C# `DerivedPerson` class inherits from the F# class
4. The C# console application creates an instance and uses all properties from the inheritance chain

## 🛠️ Requirements

- .NET 9.0 or later
- Visual Studio 2022 or Visual Studio Code with appropriate language extensions

## ▶️ Running the Project

1. Clone or download this repository
2. Open the solution in Visual Studio:
   ```bash
   Welcome2CIL.sln
   ```
3. Build the solution (Ctrl+Shift+B)
4. Run the project (F5 or Ctrl+F5)

Expected output:
```
Hello, Micheal!
```
