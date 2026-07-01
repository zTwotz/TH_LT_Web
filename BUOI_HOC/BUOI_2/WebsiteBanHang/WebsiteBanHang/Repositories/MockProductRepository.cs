using WebsiteBanHang.Models;

namespace WebsiteBanHang.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public MockProductRepository()
        {
            _products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Sản Phẩm 1",
                    Price = 100,
                    Description = "Mô tả sản phẩm 1",
                    CategoryId = 1,
                    ImageUrl = "/images/p1.jpg"
                },
                new Product
                {
                    Id = 2,
                    Name = "Sản Phẩm 2",
                    Price = 150,
                    Description = "Mô tả sản phẩm 2",
                    CategoryId = 1,
                    ImageUrl = "/images/p2.jpg"
                },
                new Product
                {
                    Id = 3,
                    Name = "Sản Phẩm 3",
                    Price = 120,
                    Description = "Mô tả sản phẩm 3",
                    CategoryId = 2,
                    ImageUrl = "/images/p3.jpg"
                }
            };
        }

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var oldProduct = _products.FirstOrDefault(p => p.Id == product.Id);
            if (oldProduct != null)
            {
                oldProduct.Name = product.Name;
                oldProduct.Price = product.Price;
                oldProduct.Description = product.Description;
                oldProduct.CategoryId = product.CategoryId;
                oldProduct.ImageUrl = product.ImageUrl;
                oldProduct.ImageUrls = product.ImageUrls;
            }
        }

        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }
    }
}