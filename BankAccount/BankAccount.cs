using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class BankAccount
    {
        private decimal balance;
        private decimal intrest;
        private string accountNumber;
        private string pin;
       // private Person accountHolder;


        public BankAccount(decimal intrest, string accountNumber, decimal intialDeposit, string pin)
        {
            balance = intialDeposit;
            this.intrest = intrest;
            this.accountNumber = accountNumber; 
            this.pin = pin;
        }

        //create a method that does a deposit

        public void Deposit(string accountNumber, decimal amount)
        {
            if(accountNumber == this.accountNumber)
            {
                this.balance += amount;
            }
        }

        public void Withdrawl(string accountNumber, decimal amount)
        {
            if (accountNumber == this.accountNumber)
            {
                if(amount <= balance)
                {
                    this.balance -= amount;
                }
            }
        }

        public decimal GetBalance(string pin)
        { 
            if(this.pin == pin)
                return balance;
            else
            {
                throw new Exception("Invalid Pin!");
            }
        }
    }
}
