using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork_3
{
    internal class BankAccount
    {
        private uint balance;
        public uint Balance { get; private set; }
        public string Name { get; set; }
        public uint AccountNumber { get; set; }
        public void Deposit(uint amount)
        {
            Balance += amount;
        }
        public void WithDraw(uint amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Ошибка, недостаточно средств");
            }
        }
    }
}
