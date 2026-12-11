# Bank Account Project - Inheritance

A C# console project about **bank accounts**, built to practice class inheritance. A shared base class holds the common account data, and each account type inherits from it and adds its own behavior.

## Project Structure

```
BankAccountProject/
├── BasicAccount.cs      # Base class - common account data and behavior
├── CheckingAccount.cs   # Checking account with a permitted overdraft
├── SavingAccount.cs     # Saving account locked until an end date
├── BusinessAccount.cs   # Business account (inherits from CheckingAccount)
├── BankServices.cs      # A bank that holds and queries all the accounts
└── Program.cs           # Main + tests
```

## Class Hierarchy

```
BasicAccount
└── CheckingAccount
    └── BusinessAccount

BasicAccount
└── SavingAccount
```

## The Classes

### `BasicAccount` (base class)
Holds what every account shares: bank number, location number, account number, owner ID and balance. Only the balance is `protected` - the subclasses never modify the rest directly, so private keeps them safe from accidental misuse.

| Member | Description |
| --- | --- |
| `BasicAccount(bank, location, account, ownerID)` | Creates an account |
| `GetBankNumber()` / `GetLocationNumber()` / `GetAccountNumber()` / `GetOwnerID()` / `GetAccountBalance()` | Read the account data |
| `Deposit(amount)` | Adds a positive amount and returns `true`; otherwise returns `false` |
| `ToString()` | Returns the account details as text |

`Withdraw` is not here on purpose - each account type withdraws differently.

### `CheckingAccount : BasicAccount`
Adds a permitted overdraft: a positive withdrawal succeeds if the resulting balance is at or above the negative overdraft limit. The class has a default-limit constructor and one that takes a custom limit.

### `SavingAccount : BasicAccount`
Adds a saving end date. `Withdraw(withdrawDate)` releases the whole balance only on or after the end date.

### `BusinessAccount : CheckingAccount`
Adds a business name with `GetBusinessName()` and `SetBusinessName(newBusinessName)`. `PaycheckForCheckingAccount(paymentAmount, accountToPay)` pays from the business account into another checking account if the withdrawal succeeds. Pass a non-null destination account.

### `BankServices`
The "bank" itself - holds an array of accounts and answers questions about them:

- **Manage and look up accounts:** `Add`, `GetAccounts`, `SetAccounts`, and `GetAccountDetails(accountNumber)`. `GetAccountCount(accountNumber)` counts all accounts of the owner of that account number.
- **Queries:** `GetAccountsWithID(id)` (all accounts of one owner), `GetIDRichest()` (owner with the highest total balance across their accounts, including overdrafts)
- **Reports:** `ZeroSavings()` (saving accounts with zero balance), `LoanSuggestion()` (who should be offered a loan)

## Running the Project

Open the C# Console App in Visual Studio. If you are starting from the source files, add them to a Console App project and use the repository's `Program.cs` as the entry point.

`Main` calls `TestBankServices()`, which prints actual and expected results for the bank-service exercises. The checks include a full account array, empty slots, a null account array, and an owner whose overdraft changes who has the highest total balance. The individual account test calls in `Main` are commented out.

## Author

Eitan
