using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLID_Fundamentals.Interfaces;

namespace SOLID_Fundamentals.Models
{
    public abstract class Account : IInterestBearing
    {
        public decimal Balance { get; protected set; }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public abstract void Withdraw(decimal amount);

        public virtual decimal CalculateInterest()
        {
            return Balance * 0.01m;
        }
    }
}
