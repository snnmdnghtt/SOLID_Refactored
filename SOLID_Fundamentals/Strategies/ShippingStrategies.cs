using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLID_Fundamentals.Interfaces;

namespace SOLID_Fundamentals.Strategies
{
    public class StandardShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 5.00m + weight * 0.5m;
    }

    public class ExpressShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 15.00m + weight * 1.0m;
    }

    public class OvernightShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 25.00m + weight * 2.0m;
    }

    public class InternationalShipping : IShippingStrategy
    {
        public decimal Calculate(decimal weight, string destination)
        {
            return destination switch
            {
                "USA" => 30.00m,
                "Europe" => 35.00m,
                "Asia" => 40.00m,
                _ => 50.00m
            };
        }
    }
}