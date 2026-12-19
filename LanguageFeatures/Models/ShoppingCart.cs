using System.Collections;

namespace LanguageFeatures.Models
{
    public class ShoppingCart : IProductSelection
    {
        public ShoppingCart(params Product[] prods)
        {
            products.AddRange(prods);
        }

        private List<Product> products = new();

        public IEnumerable<Product>? Products { get => products; }
    }
}