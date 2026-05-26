using SOLID_Fundamentals.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Fundamentals.Interfaces
{
    public interface IInvoiceGenerator
    {
        void GenerateInvoice(Order order);
    }
}