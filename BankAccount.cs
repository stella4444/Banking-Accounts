using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace BankAccountsApp
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; protected set; }//changed from private set to protected set

        public BankAccount(string owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }               
        
        public virtual string Deposit(decimal amount) //parent class
        {
            if (amount <= 0)
                return "You cannot deposit $" + amount;
            if (amount > 20000)
                return "AML Deposit Limit Reached";
            Balance += amount;
            return "Deposit completed Successful";
        }

        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return "You cannot withdraw$" + amount;
            if (amount > Balance)
                return "You don't have enough money to withdraw";
            Balance -= amount;
            return "Withdraw completed Successful";
        }
    }
}
