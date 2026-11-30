using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccountsApp
{
    public class SavingsAccount:BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string owner, decimal interestRate) : base(owner + "(" + interestRate+"%)") 
        {
            InterestRate = interestRate;
        }

        public override string Deposit(decimal amount)//child of bankaccount.cs
        {
            if (amount<= 0)
                return "You cant deposit it $" + amount;
            if (amount > 20000)
                return "AML Deposit Limit Reached.";

            decimal interestAmount = (InterestRate / 100) * amount;
            Balance += amount + interestAmount;//balance property belongs to parent class, changed to protected set to resolve error
            return "Deposit complete successfully";
        }
    }//close SavingsAccount
}
