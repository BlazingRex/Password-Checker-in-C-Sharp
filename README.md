# Password Checker in C#

A C# Windows Forms desktop application that analyses password strength based on character requirements and password type.

## Features

- Analyse password strength and calculate a score out of 100.
- Identify passwords as Weak, Moderate, Strong, or Very Strong.
- Provide recommendations for improving password strength.
- Support three password categories:
  - **Personal:** Checks for possible years of birth.
  - **Business:** Applies a minimum length requirement of 10 characters.
  - **Administrator:** Requires at least 12 characters and two special characters.
- Display previously analysed password scores during the session.
- Generate reports containing average, highest and lowest scores, as well as password strength statistics.
- Validate the analyst's name before starting the application.

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio

## Password Scoring

The application awards up to 100 points based on five criteria:

| Requirement | Points |
|---|---:|
| At least 8 characters | 20 |
| Uppercase letter | 20 |
| Lowercase letter | 20 |
| Number | 20 |
| Special character | 20 |
| **Total** | **100** |

Additional password-type checks may reduce the score.

## Project Structure

- `Password.cs` – Base class containing password scoring, strength classification and recommendations.
- `PersonalPassword.cs` – Personal password analysis.
- `BusinessPassword.cs` – Business password analysis.
- `AdministratorPassword.cs` – Administrator password analysis.
- `PasswordManager.cs` – Manages analysed passwords and calculates report statistics.
- `StartForm.cs` – Application start screen.
- `MainForm.cs` – Main password analysis interface.
- `ReportForm.cs` – Displays password analysis statistics.

## Running the Project

1. Install Visual Studio with the .NET desktop development workload.
2. Clone this repository:

```bash
git clone https://github.com/BlazingRex/Passwor-Checker-in-C-Sharp.git
```

3. Open `Password checker.csproj` in Visual Studio.
4. Build and run the project.

**Requirement:** Windows and .NET Framework 4.7.2.

## Academic Background

This project was developed as a programming project to practise C# development, object-oriented programming, inheritance, abstract classes, Windows Forms and basic data management.

## Important Note

This application is an educational password-strength demonstration, not a professional password security auditing tool. Passwords are held in memory during the application session and are not permanently stored. Avoid entering real or sensitive passwords.
