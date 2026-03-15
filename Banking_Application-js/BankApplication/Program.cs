using System;

namespace BankConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            BankService bank = new BankService();
            int choice;

            do
            {
                Console.WriteLine("\n===== BANK MENU =====");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Exit");

                Console.Write("Enter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        bank.CreateAccount();
                        break;

                    case 2:
                        bank.Deposit();
                        break;

                    case 3:
                        bank.Withdraw();
                        break;

                    case 4:
                        bank.CheckBalance();
                        break;

                    case 5:
                        Console.WriteLine("Thank you for using the bank system.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 5);
        }
    }
}