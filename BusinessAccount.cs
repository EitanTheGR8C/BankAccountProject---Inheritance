using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class BusinessAccount : CheckingAccount//hole class is apart of part 2
    {//I have chosen to inherit from the CheckingAccount beacuse the BusinessAccount needs all the exact methods and fields that exist in the CheckingAccount class
        private string businessName;


        public BusinessAccount(int bankNumber, int locationNumber, int accountNumber, string ownerID, string businessName) :
            base( bankNumber, locationNumber, accountNumber, ownerID)//Constructor with default permitted overdraft amount

        {
            this.businessName = businessName;
        }

        public BusinessAccount(int bankNumber, int locationNumber, int accountNumber, string ownerID, double permittedOverdraftAmount, string businessName) :
            base(bankNumber, locationNumber, accountNumber, ownerID, permittedOverdraftAmount)//Regular constructor with permitted overdraft amount

        {
            this.businessName = businessName;
        }

        //All gets (except for businessName's one) are inherited from CheckingAccount - so no need for them here.
        public string GetBusinessName()
        {
            return this.businessName;
        }


        public void SetBusinessName(string newBusinessName)
        {
            this.businessName = newBusinessName;
        }

        //SetPermittedOverdraftAmount already exists in CheckingAccount so its inherited to here

        public override string ToString()
        {
            return base.ToString() +
                $", Business Name: {this.businessName}";
        }

        //Deposit method is inherited from CheckingAccount which inherites the method from BasicAccount.

        //Withdraw method is inherited from CheckingAccount

        // חשבון עובר ושב באנגלית נקרא: checking account
        public bool PaycheckForCheckingAccount(double paymentAmount, CheckingAccount accountToPay)
        {
            if( paymentAmount < 0)
                return false ;
            bool isWithdrawn = this.Withdraw(paymentAmount);
            if( !isWithdrawn )
                return false ;
            accountToPay.Deposit(paymentAmount);
            return true ;
        }
    }
}
