using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ADV_2.ProductsInfo
{
    internal class ReportService
    {
        //Using  Action and Predicate
        public void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (var product in products)
            {
                printAction(product);
            }
        }
        public List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transform)
        {
            List<T> result = new List<T>();
            foreach (var product in products)
            {
                result.Add(transform(product));
            }
            return result;
        }
        //Using Predicate<Product> to filter products based on a condition
        public List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
    }
}
