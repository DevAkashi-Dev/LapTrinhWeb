using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebsiteBanHang.Models;

namespace WebsiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Core Metrics
            var totalOrders = await _context.Orders.CountAsync();
            var pendingOrders = await _context.Orders.CountAsync(o => o.Status == "Pending");
            var totalProducts = await _context.Products.CountAsync();
            var totalUsers = await _context.Users.CountAsync();

            // Total revenue from all non-cancelled orders
            var totalRevenue = await _context.Orders
                .Where(o => o.Status != "Cancelled")
                .SumAsync(o => o.TotalPrice);

            // 2. Revenue by Status
            var revenueByStatus = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new StatusRevenueViewModel
                {
                    Status = g.Key,
                    Count = g.Count(),
                    Revenue = g.Sum(o => o.TotalPrice)
                })
                .ToListAsync();

            // 3. Top Selling Products
            var topProducts = await _context.OrderDetails
                .Include(d => d.Product)
                .Where(d => d.Order != null && d.Order.Status != "Cancelled" && d.Product != null)
                .GroupBy(d => new { d.ProductId, ProductName = d.Product!.Name, d.Product.Price, d.Product.ImageUrl })
                .Select(g => new TopProductViewModel
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    Price = g.Key.Price,
                    ImageUrl = g.Key.ImageUrl ?? "/images/default-placeholder.png",
                    TotalSold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .ToListAsync();

            // 4. Monthly Revenue for current year
            var currentYear = DateTime.Now.Year;
            var monthlyDbData = await _context.Orders
                .Where(o => o.OrderDate.Year == currentYear && o.Status != "Cancelled")
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(o => o.TotalPrice)
                })
                .ToListAsync();

            var monthlyRevenue = new decimal[12];
            foreach (var item in monthlyDbData)
            {
                if (item.Month >= 1 && item.Month <= 12)
                {
                    monthlyRevenue[item.Month - 1] = item.Revenue;
                }
            }

            // 5. Recent Orders
            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                TotalProducts = totalProducts,
                TotalUsers = totalUsers,
                RevenueByStatus = revenueByStatus,
                TopProducts = topProducts,
                MonthlyRevenue = monthlyRevenue,
                RecentOrders = recentOrders
            };

            return View(viewModel);
        }
    }

    public class DashboardViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public List<StatusRevenueViewModel> RevenueByStatus { get; set; } = new List<StatusRevenueViewModel>();
        public List<TopProductViewModel> TopProducts { get; set; } = new List<TopProductViewModel>();
        public decimal[] MonthlyRevenue { get; set; } = new decimal[12];
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }

    public class StatusRevenueViewModel
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Revenue { get; set; }
    }

    public class TopProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int TotalSold { get; set; }
    }
}
