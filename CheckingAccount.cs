using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    //For part 2 - all duplicanted things were marked out - including the inherited fields, get methods, Deposit method and changed ToSting and constructors methods to match inheritance.
    // same changes done in SavingAccount
    internal class CheckingAccount : BasicAccount
    {
        /* --- For part 2 - deleted because it it is now inhereted from BasicAccount
        private int bankNumber;
        private int locationNumber;
        private int accountNumber;
        private string ownerID;
        private double accountBalance;
        */

        private double permittedOverdraftAmount;//doesn't need to change because it doesn't change in the BusinessAccount so can stay private.
        private const double DefaultPermittedOverdraftAmount = 1000.0;

        //--- For part 2 - constractors methods changed to match inheritance rules.
        public CheckingAccount(int bankNumber, int locationNumbe, int accountNumber, string ownerID):
            base(bankNumber, locationNumbe, accountNumber, ownerID) // Constructor with default permitted overdraft amount(part 1 remark)
        {
            this.permittedOverdraftAmount = DefaultPermittedOverdraftAmount;
        }
        public CheckingAccount(int bankNumber, int locationNumbe, int accountNumber, string ownerID, double permittedOverdraftAmount):
            base(bankNumber, locationNumbe, accountNumber, ownerID) //regular constructor with permitted overdraft amount(part 1 remark)  
        {
            SetPermittedOverdraftAmount(permittedOverdraftAmount);
        }


        /* --- For part 2 - deleted because it it is now inhereted from BasicAccount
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
        */

        public double GetPermittedOverdraftAmount()
        { return this.permittedOverdraftAmount; }
        public void SetPermittedOverdraftAmount(double permittedOverdraftAmount)
        {
            if(permittedOverdraftAmount >= 0)
            {
                this.permittedOverdraftAmount = permittedOverdraftAmount;
            }
        }

        //--- For part 2 - ToString method changed to match inheritance rules.
        public override string ToString()
        {
            return base.ToString() +
                $", Permitted Overdraft Amount: {this.permittedOverdraftAmount}";
        }

        /* --- For part 2 - deleted because it it is now inhereted from BasicAccount
        public bool Deposit(double amount)
        {
            if (amount > 0)
            {
                this.accountBalance += amount;
                return true;
            }
            return false;
        }
        */

        public bool Withdraw(double amount)
        {
            if (amount > 0 && this.accountBalance - amount >= -this.permittedOverdraftAmount)
            {
                this.accountBalance -= amount;
                return true;
            }
            return false;
        }
    }
}
