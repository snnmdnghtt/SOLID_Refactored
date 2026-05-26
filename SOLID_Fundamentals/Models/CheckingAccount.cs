using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLID_Fundamentals.Models;

namespace SOLID_Fundamentals.Models
{
    public class CheckingAccount : Account
    {
        public decimal OverdraftLimit { get; } = 500m;

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < -OverdraftLimit)
                throw new InvalidOperationException("Overdraft limit exceeded");
            Balance -= amount;
        }
    }
}