using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    //For part 2 - all duplicanted things were marked out - including the inherited fields, get methods, Deposit method and changed ToSting and constructor method to match inheritance.
    internal class SavingAccount : BasicAccount
    {
        /* --- For part 2 - deleted because it it is now inhereted from BasicAccount
        private int bankNumber;
        private int locationNumber;
        private int accountNumber;
        private string ownerID;
        private double accountBalance;
        */
        private DateTime savingEndDate; //we didn't make anything called Date so I assume meant DateTime (part 1)


        //--- For part 2 - constractor method changed to match inheritance rules.
        public SavingAccount(int bankNumber, int locationNumber, int accountNumber, string ownerID, DateTime savingEndDate) :
            base(bankNumber, locationNumber, accountNumber, ownerID)
        {
            this.savingEndDate = savingEndDate;
        }

        /* --- For part 2 - deleted because it it is now inhereted from BasicAccount.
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

        public DateTime GetSavingEndDate()
        { return this.savingEndDate; }
        public void SetSavingEndDate(DateTime savingEndDate)
        {
            this.savingEndDate = savingEndDate;
        }

        // --- For part 2 - ToString method changed to match inheritance rules.
        public override string ToString()
        {
            return base.ToString() +
                $", Saving End Date: {this.savingEndDate}";
        }
        /* --- For part 2 - deleted because it it is now inherited from BasicAccount.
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


        // Withdraws the entire saving balance, but only if withdrawDate is on/after savingEndDate. (part 1)
        public bool Withdraw(DateTime withdrawDate)
        {
            if (withdrawDate >= this.savingEndDate)
            {
                this.accountBalance = 0.0;
                return true;
            }
            return false;
        }

    }
}
