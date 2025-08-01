using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_class_Objects
{
    internal class BankAccount
    {
        private string accounHolderName;
        private double balance;

        private static double interestRate = 0.05;
        public BankAccount(string name, double initialBalance)
        {
            accounHolderName = name;
            balance = initialBalance;
        }
        //syntax for defing propery in C# is 
        //public <type> <propertyName> { get; set; }
        //anything defined as property is a member of the class that can be accessed like a field but has
        //additional functionality like validation or logic in the get/set accessors.
        public string AccountHolderName
        {
            get { return accounHolderName; }
            set { accounHolderName = value; }
        }
        public double Balance
        {
            get { return balance; }
        }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}. New Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
        }
        public static double GetInterestRate() // Static method to get interest rate as
                                               // only static members can be accessed without an instance of the class
        {
            return interestRate;
        }

    }
}
