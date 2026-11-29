# COP2360 - Handling Division and Conversion Exceptions

C# console app that takes two numbers as strings, converts them to integers, and divides them.
It uses `try-catch` blocks to handle errors instead of crashing.

## Exceptions handled
- `FormatException` - input isn't a whole number (like "abc" or "4.5")
- `DivideByZeroException` - second number is 0
- `OverflowException` - number is too big or too small for an int
- `Exception` - anything else unexpected

Each error also prints the exception type, message, and time to help with debugging.

## How to run
```
cd DivisionExceptions
dotnet run
```
