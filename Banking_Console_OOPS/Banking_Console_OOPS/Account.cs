using System;
using System.Collections.Generic;
using System.Text;

namespace Banking_Console_OOPS
{
    public class Account
    {
        public int AccId;
        public string Name;
        public double Balance;

        public Account(int accId, string name, double balance)
        {
            AccId = accId;
            Name = name;
            Balance = balance;
        }
        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Deposited {amount}. New balance: {Balance}");
        }
        public void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient funds.");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"Withdrew {amount}. New balance: {Balance}");
            }
        }
        public void Display()
        {
            Console.WriteLine($"Account ID: {AccId}, Name: {Name}, Balance: {Balance}");
        }
    }
}
