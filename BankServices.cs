using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class BankServices
    {//From Part 3 & 4
        private BasicAccount[] accounts;//6

        public BankServices(int size)//asuming positive or 0
        {
            this.accounts = new BasicAccount[size];
        }

        public BasicAccount[] GetAccounts()
            { return accounts; }
        public void SetAccounts(BasicAccount[] newAccounts)
        { this.accounts = newAccounts; }

        public bool Add(BasicAccount toAdd)//7
        {
            for (int i = 0; accounts != null && i < accounts.Length; i++)
            {
                if (accounts[i] == null)
                {
                    accounts[i] = toAdd;
                    return true;
                }
            }
            return false;
        }

        public string GetAccountDetails(int accountNumber)//assuming only one exists
        {//Q8
            if (accounts == null)
                return "";
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] != null && accounts[i].GetAccountNumber() == accountNumber)
                {
                    return accounts[i].ToString();
                }
            }
            return "";
        }

        public int GetAccountCount(int accountNumber)//assuming only one exists
        {//Q9
            if (accounts == null)
                return 0;
            string id = "";
            bool found = false;
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] != null && accounts[i].GetAccountNumber() == accountNumber)
                {
                    id = accounts[i].GetOwnerID();
                    found = true;
                }
            }
            if (!found)
                return 0;
            int cnt = 0;
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] != null && accounts[i].GetOwnerID() == id)
                {
                    cnt++;
                }
            }
            return cnt;
        }

        public BasicAccount[] GetAccountsWithID(string id)//Q10
        {
            if (accounts == null)
                return null;
            BasicAccount[] accountsRet = new BasicAccount[0];

            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] != null && accounts[i].GetOwnerID() == id)
                {
                    Array.Resize(ref accountsRet, accountsRet.Length + 1);
                    accountsRet[accountsRet.Length -1] = accounts[i];
                }
            }
            if (accountsRet.Length == 0)
                return null;
            return accountsRet;
        }

        public string GetIDRichest() // Q11
        {
            if (accounts == null)
                return null;

            (string Id, double amount)[] idAndAmount = new (string, double)[accounts.Length];
            int idAndAmountCount = 0;

            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] == null)
                    continue;

                string id = accounts[i].GetOwnerID();
                double balance = accounts[i].GetAccountBalance();
                int j = 0;
                while (j < idAndAmountCount && idAndAmount[j].Id != id)
                    j++;

                if (j == idAndAmountCount)
                {
                    idAndAmount[j] = (id, balance);
                    idAndAmountCount++;
                }
                else
                {
                    idAndAmount[j].amount += balance;
                }
            }

            if (idAndAmountCount == 0)
                return null;

            int maxIndex = 0;
            for (int i = 1; i < idAndAmountCount; i++)
            {
                if (idAndAmount[i].amount > idAndAmount[maxIndex].amount)
                    maxIndex = i;
            }

            return idAndAmount[maxIndex].Id;
        }


        // === Part 4 === 
        public SavingAccount[] ZeroSavings()//Q12
        {
            if (accounts == null || accounts.Length == 0)
                return null;
            SavingAccount[] accountsRet = new SavingAccount[0];
            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] != null && accounts[i].GetType() == typeof(SavingAccount))
                {
                    if (accounts[i].GetAccountBalance() == 0)
                    {
                        SavingAccount savingAccount = (SavingAccount)accounts[i];
                        Array.Resize(ref accountsRet, accountsRet.Length + 1);
                        accountsRet[accountsRet.Length - 1] = savingAccount;
                    }
                }
            }
            if (accountsRet.Length == 0)
                return null;
            return accountsRet;
        }

        public string[] LoanSuggestion()
        {
            if (accounts == null)
                return new string[0];

            string[] result = new string[0];

            for (int i = 0; i < accounts.Length; i++)
            {
                if (accounts[i] == null)
                    continue;

                if (accounts[i] is CheckingAccount)
                {
                    CheckingAccount acc = (CheckingAccount)accounts[i];
                    double balance = acc.GetAccountBalance();

                    if (balance < 0 && -balance > acc.GetPermittedOverdraftAmount() / 2)
                    {
                        string accountType = "Checking";
                        if (acc is BusinessAccount)
                            accountType = "Business";

                        string line = $"Type:{accountType}, Num:{acc.GetAccountNumber()}, ID:{acc.GetOwnerID()}, Balance:{-balance}";

                        if (acc is BusinessAccount)
                            line += ", Business:" + ((BusinessAccount)acc).GetBusinessName();

                        Array.Resize(ref result, result.Length + 1);
                        result[result.Length - 1] = line;
                    }
                }
            }
            return result;
        }

    }
}
