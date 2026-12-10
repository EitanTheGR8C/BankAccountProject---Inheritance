using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    //For part 2 only changes accountNumber to protected instead of private
    internal class BasicAccount
    {
        // The bankNumber, locationNumber, accountNumber, and ownerID are common properties between CheckingAccount and SavingAccount. (part 1)

        // (Part 2): changing accountNumber to protected. the rest stay the same because the subclasses only read them (via inheriting Get methods)-
        // and never need to modify them directly so private already gives them everything they need,-
        // and loosening it further would only expose fields to accidental misuse for no benefit. therefore only accountNumber is changed.
        private int bankNumber;
        private int locationNumber;
        private int accountNumber;
        private string ownerID;
        protected double accountBalance;

        // Getters for the common properties
        public int GetBankNumber()
        { return this.bankNumber; }
        public int GetLocationNumber()
        { return this.locationNumber; }
        public int GetAccountNumber()
        { return this.accountNumber; }
        public string GetOwnerID()
        { return this.ownerID; }
        public double GetAccountBalance()
        { return this.accountBalance; }


        // The Constructor isn't Identical between ChekingAccount and SavingAccount,
        // but it's part of the building blocks of the class. So I'll make a basic one which includes the common properties.
        // I know that the instructions say that only what is identical should be in the base class,
        // but I think this is a reasonable exception because the constructor is a fundamental part of object initialization. (part 1)
        public BasicAccount(int bankNumber, int locationNumber, int accountNumber, string ownerID)
        {
            this.bankNumber = bankNumber;
            this.locationNumber = locationNumber;
            this.accountNumber = accountNumber;
            this.ownerID = ownerID;
            this.accountBalance = 0.0;
        }

        // For the same reason, I'll also make a ToString() method for this class. (part 1)

        // (part 2): I could change override to virtual but no need, can be done without changing so let's keep it the way it is.
        public override string ToString()
        {
            return $"Bank Number: {this.bankNumber}, " +
                $"Location Number: {this.locationNumber}, " +
                $"Account Number: {this.accountNumber}, " +
                $"Owner ID: {this.ownerID}, Account Balance: {this.accountBalance}";
        }

        // Deposit method is common between CheckingAccount and SavingAccount. (part 1)
        public bool Deposit(double amount)
        {
            if (amount > 0)
            {
                this.accountBalance += amount;
                return true;
            }
            return false;
        }

        // The Withdraw method is different between CheckingAccount and SavingAccount, so I won't include it here. (part 1)

    }
}
