using System;
using System.Collections.Generic;
using System.Text;

namespace Banking_Console_OOPS
{
    public class BankService
    {
        private List<Account> accounts = new List<Account>();

        public void CreateAccount(int accId, string name, double initialBalance)
        {
            var existingAccount = accounts.Find(a => a.AccId == accId);
            if (existingAccount != null)
            {
                Console.WriteLine("Account Already Exists.");
                    return;
            }
            Account newAccount = new Account(accId, name, initialBalance);
            accounts.Add(newAccount);
            Console.WriteLine("Account created successfully.");
        }
        public Account FindAccount(int accId)
        {
            return accounts.Find(a => a.AccId == accId);
        }
        public void Deposit(int accId, double amount)
        {
            var account = FindAccount(accId);
            if (account != null)
            {
                account.Deposit(amount);
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }
        public void Withdraw(int accId, double amount)
        {
            var account = FindAccount(accId);
            if (account != null)
            {
                account.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }
        public void DisplayAccount(int accId)
        {
            var account = FindAccount(accId);
            if (account != null)
            {
                account.Display();
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }
        public void DisplayAllAccounts()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts to display.");
                return;
            }
            foreach (var account in accounts)
            {
                account.Display();
            }
        }

    }
}
