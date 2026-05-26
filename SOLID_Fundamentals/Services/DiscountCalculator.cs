using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOLID_Fundamentals.Interfaces;
using SOLID_Fundamentals.Strategies;

namespace SOLID_Fundamentals.Services
{
    public static class DiscountStrategyFactory
    {
        public static IDiscountStrategy GetStrategy(string customerType)
        {
            return customerType switch
            {
                "Regular" => new RegularDiscount(),
                "Premium" => new PremiumDiscount(),
                "VIP" => new VipDiscount(),
                "Student" => new StudentDiscount(),
                "Senior" => new SeniorDiscount(),
                _ => new NoDiscount()
            };
        }
    }

    public static class ShippingStrategyFactory
    {
        public static IShippingStrategy GetStrategy(string shippingMethod)
        {
            return shippingMethod switch
            {
                "Standard" => new StandardShipping(),
                "Express" => new ExpressShipping(),
                "Overnight" => new OvernightShipping(),
                "International" => new InternationalShipping(),
                _ => new StandardShipping()
            };
        }
    }

    public class DiscountCalculator
    {
        public decimal CalculateDiscount(string customerType, decimal orderAmount)
        {
            var strategy = DiscountStrategyFactory.GetStrategy(customerType);
            return strategy.Calculate(orderAmount);
        }

        public decimal CalculateShippingCost(string shippingMethod, decimal weight, string destination)
        {
            var strategy = ShippingStrategyFactory.GetStrategy(shippingMethod);
            return strategy.Calculate(weight, destination);
        }
    }
}