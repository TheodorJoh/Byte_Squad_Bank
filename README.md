# Byte_Squad_Bank
Byte Squad Bank is a console banking application built in C# using .NET 10. The application simulates how a real bank would work through having login, users, accounts, transfers, loans. currency exchange and more. The project was devloped using scrumban and has an UML that is also available in the repository.

## Features
- **Login:** A User or Admin can login with their username + 4-digit pincode. The login also has two different lockouts.
  - A global lockout after 3 failed login attemps. The lockout lasts for 3 minutes.
  - A user specific lockout after 3 failed pincode confirmations for example when trying to do a transfer between users. The lockout lasts for 3 minutes.
- **Accounts:** A user can create either a checking account or saving account with interest.
- **Transfers:** Move money between your own accounts or to other customers.
- **Pending Transcations** Transactions between customers are queued and executed every 15 minutes.
- **Loans** Borrow money up to 5 times your capital with a interest rate of 5%.
- **Currencies** Has support for three different currencies (SEK, USD and EUR) with automatic conversion from SEK to the right currency. Gets new exchange rates every day from an API.
- **Admin controls** Admins can create Users, view all users, view a users transactions, update exchange rates.

## How to run
1. Clone or download the reposity
2. Open the solution in a IDE or in the terminal.
3. Build the project.
4. Run the application.
5. Log in with one of the default users

| Role | Username | Pincode |
| --- | --- | --- |
| Admin | Anas | 2000 |
| Customer | Theodor | 2003 |
| Customer | Felix | 1234 |

## Technical Overview
- **Language** C# (.NET 10).
- **Primary classes** PrivateCustomer, `Admin`, `CheckinsAccount`, `SavingsAccount`, `Transaction`, `Loan`, `Currency`.
- **Managers** `UserManagement`, `AccountManagement`, `TransactionManagement`, `CurrencyManagement`, `LoanManagement`.
- **Saving to files** Exchange rates are saved to the file `last_rate_update.txt` so that exchange rates presist between runs.
- **API** [open.er-api.com](https://open.er-api.com) is used to obtain exchange rates each day.

## Code structure

The application is built around a central `Bank` class that acts as the heart. The class Initializes all the managers and gives them the required dependencies. Below is an overview of the classes and what they do.

### Managers

| Class | Function |
| --- | --- |
| `Bank` | Acts as the heart of the aplication. Creates and give all the managers their dependencies. Creates the default users.|
| `UserManagement` | Handles user creation, user login validation, finding and showing users and changing usernames.|
| `AccountManagement` | Handles account creating, showing and finding accounts.|
| `TransactionManagement` | Handles creating, queing and completing transactions. Completes pending transactions every 15 minutes. |
| `CurrencyManagement` | Handles updating exchange rates and converting between currencies.|
| `LoanManagement` | Handles the application of loans and maximum loan amounts.|

### Users
| Class | Function |
| --- | --- |
| `User` | Abstract class. Holds `UserID`, `Username`, `Pincode` `FailedPinAttempts`, `LockedOut`, `BLockedOutTime`. Handles the amount of pin attempts a users has used.|
| `Admin` | Inherits from `User`. Represents a bank admin. Can access the admin menu.|
| `PrivateCustomer` | Inherits from `User`. Represents a bank customer. Can access the customer menu. Adds a list of `Loan` objects. |

### Accounts
| Class | Function |
| --- | --- |
| `Account` | Abstract class. Holds `Name`, `Currency` and `Balance`. Handles removing and adding money to the account balance.|
| `CheckinsAccount` | Inherits from `Account`. Represents a checking account.|
| `SavingsAccount` | Inherits from `Account`. Represents a savings account. Adds `interest` and `LastInterestTime` for interest time checking.|

### Transactions
| Class | Function |
| --- | --- |
| `Transaction` |Represents a single transfer. Holds `SenderID` and `ReceiverID`, `SenderUsername` and `ReceiverUsername`, `SenderAccount` and `ReceiverAccount`, `Amount`, `DateSent` and `DateReceived`, `CompletedTransaction`.|

### Loans
| Class | Function |
| --- | --- |
| `Loan` | Represents a Loan. Holds the borrowed `Amount` and the calculated `Interest`.|

### Currency
| Class | Function |
| --- | --- |
| `Currency` | Represents a currency (SEK, EUR, USD). Holds `Code` and `name`. It also include a staitc list of all currencies.|

### Menus
| Class | Function |
| --- | --- |
| `CustomerMenu` | Handles displaying the customer menu and handles all the customers actions for example transfer, deposits, loans and more.|
| `AdminMenu` | Handles displaying the admin menu and handles all admin actions for example creating users, updating exchange rates and more.|

### Helpers
| Class | Function |
| --- | --- |
| `Run` | Instantiates the bank class. Handles the login loop, global lockout and redirects to the correct menu. |
| `BankLogo` | Displays the ASCII art logo for the bank when trying to login. |
| `Helper_Methods` | A class with static methods for helping other classes. For example helping with pincode confirmation, input validation and more.|

## Creators
- **Theodor Johansson**
- **Albion Demiri**
- **Felix Grähs**
