using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15_5
{
    public interface IDeposit
    {
        void Deposit(decimal amount);
    }
    public interface IWithdraw
    {
        bool Withdraw(decimal amount);
    }
    public interface ITransfer
    {
        bool Transfer(decimal amount, BankAccount targetAccount);
    }
    public class BankAccount : IDeposit, IWithdraw, ITransfer
    {
        public decimal Balance { get; private set; }

        public BankAccount(decimal initialBalance = 0)
        {
            Balance = initialBalance;
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
            else
            {
                Console.WriteLine("Сумма для внесения должна быть больше 0");
            }
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма для снятия должна быть больше 0");
                return false;
            }
            if (Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
                return false;
            }
        }
        public bool Transfer(decimal amount, BankAccount targetAccount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть больше 0");
                return false;
            }
            if (Withdraw(amount))
            {
                targetAccount.Deposit(amount);
                return true;
            }
            else
            {
                return false;
            }
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                BankAccount[] accounts = new BankAccount[2];

                accounts[0] = new BankAccount(788890);
                accounts[1] = new BankAccount(1000);

                Console.WriteLine($"Баланс счёта 1: {accounts[0].Balance}");
                Console.WriteLine($"Баланс счёта 2: {accounts[1].Balance}");

                Console.WriteLine("Перевод 55555 с счёта 1 на счёт 2...");
                accounts[0].Transfer(55555, accounts[1]);

                Console.WriteLine($"Баланс счёта 1: {accounts[0].Balance}");
                Console.WriteLine($"Баланс счёта 2: {accounts[1].Balance}");

                Console.ReadLine();
            }
        }
    }
}