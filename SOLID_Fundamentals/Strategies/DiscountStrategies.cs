using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLID_Fundamentals.Interfaces;

namespace SOLID_Fundamentals.Strategies
{
    public class RegularDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.05m;
    }

    public class PremiumDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.10m;
    }

    public class VipDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.15m;
    }

    public class StudentDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.08m;
    }

    public class SeniorDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => orderAmount * 0.07m;
    }

    public class NoDiscount : IDiscountStrategy
    {
        public decimal Calculate(decimal orderAmount) => 0;
    }
}
