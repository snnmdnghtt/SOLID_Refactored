using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLID_Fundamentals.Models;

namespace SOLID_Fundamentals.Models
{
    public class SavingsAccount : Account
    {
        public decimal MinimumBalance { get; } = 100m;

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
                throw new InvalidOperationException("Cannot go below minimum balance");
            Balance -= amount;
        }
    }
}