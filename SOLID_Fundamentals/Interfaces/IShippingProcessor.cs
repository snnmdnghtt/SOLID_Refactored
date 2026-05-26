using SOLID_Fundamentals.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Fundamentals.Interfaces
{
    public interface IShippingProcessor
    {
        void ShipOrder(Order order);
    }
}
