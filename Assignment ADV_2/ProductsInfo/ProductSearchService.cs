using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ADV_2.ProductsInfo
{
    internal class ProductSearchService
    {
        //Using Lambda
        public List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> Result= new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    Result.Add(product);
                }
            }
            return Result;
        }
    }
}
