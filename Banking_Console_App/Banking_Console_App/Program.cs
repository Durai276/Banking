using System;

namespace Bank;

class Program
{
    public int Withdraw(int amount, int balance)
    {
        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance");
            return balance;
        }

        Console.WriteLine($"The amount withdrawn is {amount}");
        balance -= amount;
        Console.WriteLine($"The updated balance is {balance}");
        return balance;
    }

    public int Deposit(int amount, int balance)
    {
        Console.WriteLine($"The amount deposited is {amount}");
        balance += amount;
        Console.WriteLine($"The updated balance is {balance}");
        return balance;
    }

    public void ShowAccount(int id, string name, int balance)
    {
        Console.WriteLine($"Account Id : {id}");
        Console.WriteLine($"Name       : {name}");
        Console.WriteLine($"Balance    : {balance}");
    }

    public void Exit()
    {
        Console.WriteLine("Thank you for using our banking app. Goodbye!");
    }

    public static void Main(string[] args)
    {
        int[] accId = new int[10];
        string[] accName = new string[10];
        int[] balance = new int[10];

        int count = 0;

        Program p = new Program();

        while (true)
        {
            Console.WriteLine("*** Welcome to Bank Management System ***");
            Console.WriteLine();
            Console.WriteLine("What you want to do:");
            Console.WriteLine("1. Create account");
            Console.WriteLine("2. Show account information");
            Console.WriteLine("3. Deposit from account");
            Console.WriteLine("4. Withdraw from account");
            Console.WriteLine("5. Show all account with id");
            Console.WriteLine("6. Clear screen");
            Console.WriteLine("7. Exit");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter Account Id:");
                    accId[count] = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter Name:");
                    accName[count] = Console.ReadLine();

                    Console.WriteLine("Enter Initial Balance:");
                    balance[count] = Convert.ToInt32(Console.ReadLine());

                    count++;

                    Console.WriteLine("Account created successfully");
                    break;

                case 2:
                    Console.WriteLine("Enter Account Id:");
                    int id = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < count; i++)
                    {
                        if (accId[i] == id)
                        {
                            p.ShowAccount(accId[i], accName[i], balance[i]);
                        }
                    }
                    break;

                case 3:
                    Console.WriteLine("Enter Account Id:");
                    int depId = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter deposit amount:");
                    int depAmount = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < count; i++)
                    {
                        if (accId[i] == depId)
                        {
                            balance[i] = p.Deposit(depAmount, balance[i]);
                        }
                    }
                    break;

                case 4:
                    Console.WriteLine("Enter Account Id:");
                    int witId = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Enter withdraw amount:");
                    int witAmount = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < count; i++)
                    {
                        if (accId[i] == witId)
                        {
                            balance[i] = p.Withdraw(witAmount, balance[i]);
                        }
                    }
                    break;

                case 5:
                    for (int i = 0; i < count; i++)
                    {
                        Console.WriteLine($"Id: {accId[i]}  Name: {accName[i]}  Balance: {balance[i]}");
                    }
                    break;

                case 6:
                    Console.Clear();
                    break;

                case 7:
                    p.Exit();
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

            Console.WriteLine();
        }
    }
}
