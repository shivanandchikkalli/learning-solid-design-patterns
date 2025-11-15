using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principles
{

    public class OCP
    {

        public decimal CalculateDiscount(string type)
        {
            if (type == "Seasonal") return 10;
            if (type == "Clearance") return 20;  // ❌ modifying existing code
            return 0;
        }

    }


    //----------------------------------------------------------------------------------------------------------



    public interface IDiscount
    {
        decimal GetDiscount();
    }

    public class SeasonalDiscount : IDiscount
    {
        public decimal GetDiscount() => 10;
    }

    public class ClearanceDiscount : IDiscount
    {
        public decimal GetDiscount() => 20;
    }

    public class DiscountCalculator
    {
        public decimal Calculate(IDiscount discount) =>
            discount.GetDiscount();   // extensible
    }





    // ----------------------------------------------------------------------------------------------------------------------------------------------


    public class ProductX
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public decimal GetDiscountedPrice() => Price * 0.9m; // ❌ adding new logic
        public bool IsPremium() => Price > 1000;              // ❌ more logic added
    }


    // Existing class should not be modified, instead we extend its functionality using extension methods
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public string DoSomething()
        { 
            return "Doing something";
        }
    }


    public static class ProductExtensions
    {
        public static decimal ApplyDiscount(this Product product, decimal percentage)
        {
            return product.Price - (product.Price * percentage / 100);
        }

        public static bool IsPremium(this Product product)
        {
            return product.Price > 1000;
        }

        public static string FormatName(this Product product)
        {
            return $"{product.Name.ToUpper()} - ${product.Price}";
        }
    }
}
