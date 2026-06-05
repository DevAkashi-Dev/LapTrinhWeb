using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
                new Product { Id = 1, Name = "iPhone 15 Pro Max", Price = 34990000, Description = "Thiết kế titan bền bỉ, chip A17 Pro mạnh mẽ, hệ thống camera nâng cấp vượt trội.", ImageUrl = "/images/iphone15.jpg", CategoryId = 1 },
                new Product { Id = 2, Name = "MacBook Air M3 2024", Price = 27990000, Description = "Mỏng nhẹ đỉnh cao, hiệu năng vượt giới hạn với chip Apple M3 thế hệ mới nhất.", ImageUrl = "/images/macbook.jpg", CategoryId = 2 },
                new Product { Id = 3, Name = "Sony WH-1000XM5", Price = 6490000, Description = "Tai nghe chống ồn đỉnh cao, thời lượng pin ấn tượng, âm thanh độ phân giải cao.", ImageUrl = "/images/sony.jpg", CategoryId = 3 },
                new Product { Id = 4, Name = "iPad Pro M4 2024", Price = 28490000, Description = "Màn hình OLED Tandem siêu sáng, thiết kế siêu mỏng và hiệu năng xử lý AI vượt bậc.", ImageUrl = "/images/ipad.jpg", CategoryId = 4 },
                new Product { Id = 5, Name = "Bàn phím cơ Keychron K2", Price = 1890000, Description = "Bàn phím cơ không dây nhỏ gọn, tương thích hoàn hảo với MacOS và Windows.", ImageUrl = "/images/keychron.jpg", CategoryId = 5 }
            };
        }

        public Task<IEnumerable<Product>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Product>>(_products);
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task AddAsync(Product product)
        {
            product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.ImageUrl = product.ImageUrl;
                existingProduct.CategoryId = product.CategoryId;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return Task.CompletedTask;
        }
    }
}
