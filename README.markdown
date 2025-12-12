Clean Code Refactoring Demo: Shape Calculator
This repository contains a simple Shape Calculator project implemented in multiple languages (Python, C#, TypeScript, and Vanilla JavaScript). The code is intentionally written with violations of Clean Code principles (e.g., SRP violations, poor naming, large functions, duplication) based on Robert C. Martin's Clean Code, up to Chapter 14.
It is designed for a book club demo where participants pull the code, refactor it in ~5-minute increments (totaling ~45 minutes), and discuss improvements focusing on:

SRP: Single Responsibility Principle – Split classes/functions to single responsibilities.
Clear Naming: Use intention-revealing names to reduce comments.
Small Functions: Refactor into small, single-purpose functions.
DRY: Eliminate duplication for maintainability.

The project processes a hard-coded list of shapes (circle, square, rectangle, triangle), calculates areas and perimeters, and prints results.
Expected Output
textCircle area: 78.5 peri: 31.400000000000002
Square area: 25 peri: 20
Rect area: 24 peri: 20
Triangle area: 6.0 peri: 12
Prerequisites

Git: Installed to clone the repo.
Language-specific tools (detailed below).
A terminal or command prompt.

Clone the repo:
Bashgit clone <repo-url>
cd <repo-folder>
(If you are using separate repositories per language, clone each one accordingly.)
Running the Python Version
File: shape_calc.py

Ensure Python 3.x is installed (download from python.org).
Open a terminal and navigate to the folder containing shape_calc.py.
Run the script:Bashpython shape_calc.py(On some systems, use python3 shape_calc.py.)
Verify the output matches the expected results above.

Running the C# Version
File: Program.cs (in a .NET console app project)

Ensure .NET SDK is installed (download from dotnet.microsoft.com).
If not already set up, create a new console project:Bashdotnet new console -o ShapeCalcCSharp
cd ShapeCalcCSharpReplace the generated Program.cs with the provided one.
Build the project:Bashdotnet build
Run the application:Bashdotnet run
Verify the output matches the expected results above.

Note: The code uses List<Dictionary<string, double>> for shapes with an intentional "type" hack – great for refactoring discussions!
Running the TypeScript Version
File: shapeCalc.ts

Ensure Node.js is installed (download from nodejs.org).
Install TypeScript globally (if not already):Bashnpm install -g typescript ts-node
Open a terminal and navigate to the folder containing shapeCalc.ts.
Run the script directly with ts-node:Bashts-node shapeCalc.tsAlternatively, compile first:Bashtsc shapeCalc.ts
node shapeCalc.js
Verify the output matches the expected results above.

Running the Vanilla JavaScript Version
File: shapeCalc.js

Ensure Node.js is installed (download from nodejs.org).
Open a terminal and navigate to the folder containing shapeCalc.js.
Run the script:Bashnode shapeCalc.js
Verify the output matches the expected results above.

Note: This is pure ES6+ JavaScript with no dependencies or build steps.
Refactoring Instructions

Pull the code and create your own branch:Bashgit checkout -b my-refactor
Run the initial version to confirm it works.
Refactor in small steps (≈5 minutes each):
Rename variables and functions for clarity.
Replace magic numbers (e.g., 3.14) with well-named constants.
Extract area and perimeter calculations into small, single-purpose functions.
Separate printing/formatting from calculation logic (SRP).
Eliminate duplicated logic (e.g., shared perimeter calculations).
Break down complex parts (e.g., Heron's formula).
Introduce shape-specific classes/objects (moving toward polymorphism).
Consider loading shape data separately.

Commit after each meaningful step with descriptive messages.
Discuss as a group: How does each change align with Clean Code principles?

If you encounter issues, double-check environment setup or look for typos. Enjoy the refactoring session!
