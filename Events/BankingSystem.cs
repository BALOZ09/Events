using System;

namespace Events
{
    internal class BankingSystem
    {
        private decimal balance;

        public BankingSystem(decimal initialBalance = 0)
        {
            balance = initialBalance;
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Current balance: ${balance}");
        }

        public void WithdrawMoney()
        {
            Console.Write("Enter amount to withdraw: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Successfully withdrawn ${amount}");
                }
                else
                {
                    Console.WriteLine("Insufficient balance!");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount!");
            }
        }

        public void AddMoney()
        {
            Console.Write("Enter amount to add: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                balance += amount;
                Console.WriteLine($"Successfully added ${amount}");
            }
            else
            {
                Console.WriteLine("Invalid amount!");
            }
        }
    }
}
