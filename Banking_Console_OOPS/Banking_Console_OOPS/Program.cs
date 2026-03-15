using System;
using System.Collections.Generic;
using System.Text;
namespace Banking_Console_OOPS;
public class Program
{
    public static void Main(string[] args)
    {
        BankService bankService = new BankService();
        while (true)
        {
        Console.WriteLine("Welcome to the Banking Service!!");
        Console.WriteLine();
        Console.WriteLine("1. Create Account");
        Console.WriteLine("2. Deposit");
        Console.WriteLine("3. Withdraw");
        Console.WriteLine("4. Display Account");
        Console.WriteLine("5. Display All Accounts");
        Console.WriteLine("6. Clear Screen");
        Console.WriteLine("7. Exit");
        int choice  = Convert.ToInt32(Console.ReadLine());
       
            if (choice == 1)
            {
                Console.WriteLine("Enter Account ID:");
                int accId = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Account Holder Name:");
                string name = Console.ReadLine();
                Console.WriteLine("Enter Initial Balance:");
                double initialBalance = Convert.ToDouble(Console.ReadLine());
                bankService.CreateAccount(accId, name, initialBalance);
            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter Account ID:");
                int accId = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Amount to Deposit:");
                double amount = Convert.ToDouble(Console.ReadLine());
                bankService.Deposit(accId, amount);
            }
            else if (choice == 3)
            {
                Console.WriteLine("Enter Account ID:");
                int accId = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Amount to Withdraw:");
                double amount = Convert.ToDouble(Console.ReadLine());
                bankService.Withdraw(accId, amount);
            }
            else if (choice == 4)
            {
                Console.WriteLine("Enter Account ID:");
                int accId = Convert.ToInt32(Console.ReadLine());
                bankService.DisplayAccount(accId);
            }
            else if (choice == 5)
            {
                bankService.DisplayAllAccounts();
            }
            else if (choice == 6)
            {
                Console.Clear();
            }
            else if (choice == 7)
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid Choice");
            }
        }
    }
}