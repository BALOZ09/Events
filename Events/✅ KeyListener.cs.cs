using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events
{
    internal class KeyListener
    {
        public event EventHandler? OnBalanceCheck;
        public event EventHandler? OnWithdraw;
        public event EventHandler? OnAddMoney;

        public void StartListening()
        {
            Console.WriteLine("Press W to withdraw, B to show balance, A to add money, ESC to exit.");

            while (true)
            {
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.W:
                        OnWithdraw?.Invoke(this, EventArgs.Empty);
                        break;

                    case ConsoleKey.B:
                        OnBalanceCheck?.Invoke(this, EventArgs.Empty);
                        break;

                    case ConsoleKey.A:
                        OnAddMoney?.Invoke(this, EventArgs.Empty);
                        break;

                    case ConsoleKey.Escape:
                        Console.WriteLine("Exiting...");
                        return;
                }
            }
        }
        }
}
