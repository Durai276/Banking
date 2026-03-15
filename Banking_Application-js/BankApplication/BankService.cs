using System;
using System.Collections.Generic;

namespace BankConsoleApp
{
    public class BankService
    {
        List<BankAccount> accounts = new List<BankAccount>();

        public void CreateAccount()
        {
            Console.Write("Enter Account Number: ");
            int accNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Initial Balance: ");
            double balance = Convert.ToDouble(Console.ReadLine());

            accounts.Add(new BankAccount(accNo, name, balance));
            Console.WriteLine("Account created successfully!");
        }

        public BankAccount FindAccount(int accNo)
        {
            foreach (var acc in accounts)
            {
                if (acc.AccountNumber == accNo)
                    return acc;
            }
            return null;
        }

        public void Deposit()
        {
            Console.Write("Enter Account Number: ");
            int accNo = Convert.ToInt32(Console.ReadLine());

            var account = FindAccount(accNo);

            if (account != null)
            {
                Console.Write("Enter amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                account.Deposit(amount);
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }

        public void Withdraw()
        {
            Console.Write("Enter Account Number: ");
            int accNo = Convert.ToInt32(Console.ReadLine());

            var account = FindAccount(accNo);

            if (account != null)
            {
                Console.Write("Enter amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                account.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }

        public void CheckBalance()
        {
            Console.Write("Enter Account Number: ");
            int accNo = Convert.ToInt32(Console.ReadLine());

            var account = FindAccount(accNo);

            if (account != null)
            {
                account.Display();
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }
    }
}