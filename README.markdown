# Clean Code Refactoring Demo: Shape Calculator

git clone https://github.com/hebertdl/Shape_Calculator.git

This repository contains a simple **Shape Calculator** project implemented in multiple languages:

- Python
- C#
- TypeScript
- Vanilla JavaScript

The code is **intentionally written poorly**, violating key Clean Code principles from Robert C. Martin's *Clean Code* (up to Chapter 14). Common issues include:

- Violations of the **Single Responsibility Principle (SRP)**
- Poor, unclear naming
- Large, complex functions
- Code duplication

This project is designed for **book club demos** or learning sessions. Participants clone the code and refactor it collaboratively in short ~5-minute increments (total ~45 minutes), discussing improvements along the way.

## Refactoring Goals

Focus on applying these Clean Code principles:

- **SRP**: Split classes/functions so each has a single responsibility.
- **Clear Naming**: Use intention-revealing names to make code self-documenting.
- **Small Functions**: Break code into small, focused functions that do one thing.
- **DRY (Don't Repeat Yourself)**: Eliminate duplication for better maintainability.

## Functionality

The program processes a hard-coded list of shapes (circle, square, rectangle, triangle), calculates their **area** and **perimeter**, and prints the results.

### Expected Output
Circle area: 78.5 peri: 31.400000000000002
Square area: 25 peri: 20
Rect area: 24 peri: 20
Triangle area: 6.0 peri: 12


## Prerequisites

- Git (to clone the repository)
- Terminal or command prompt
- Language-specific tools (see below)

### Clone the Repository

git clone <repo-url>
cd <repo-folder>

## Running the Code

### Python Version (`shape_calc.py`)

**Requirements**: Python 3.x


python shape_calc.py
### or on some systems
python3 shape_calc.py


### C# Version (Program.cs)
**Requirements**: .NET SDK
dotnet new console -o ShapeCalcCSharp
cd ShapeCalcCSharp
# Replace the generated Program.cs with the provided one
dotnet build
dotnet run


# Typescript version 
npm install -g typescript ts-node  # if not already installed
ts-node shapeCalc.ts

# Vanilla JavaScript Version (shapeCalc.js)
node shapeCalc.js


# Refactoring Instructions

git checkout -b my-refactor




Run the original code to confirm it works and matches the expected output.
Refactor in small, incremental steps (~5 minutes each):
Rename variables/functions for clarity
Replace magic numbers (e.g., 3.14) with named constants
Extract area/perimeter logic into small, single-purpose functions
Separate calculation from printing/formatting (SRP)
Remove duplicated code
Break down complex logic (e.g., Heron's formula)
Introduce shape-specific classes/objects (toward polymorphism)
Consider separating shape data from processing

Commit after each meaningful change with a descriptive message.
Discuss as a group: How does each change improve the code according to Clean Code principles?

Enjoy the Session!
This hands-on exercise is a great way to internalize Clean Code practices. Have fun refactoring, discussing, and improving the codebase together!
If you run into issues, double-check your environment setup or look for typos.
Happy coding! 🚀

