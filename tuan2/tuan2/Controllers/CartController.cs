using Microsoft.AspNetCore.Mvc;
using tuan2.Models;
using tuan2.Repositories;
using tuan2.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace tuan2.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _productRepository;
        private const string CartSessionKey = "CartSessionKey";

        public CartController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Lấy giỏ hàng từ Session
        private List<CartItem> GetCartItems()
        {
            var cart = HttpContext.Session.Get<List<CartItem>>(CartSessionKey);
            return cart ?? new List<CartItem>();
        }

        // Lưu giỏ hàng vào Session
        private void SaveCartItems(List<CartItem> cart)
        {
            HttpContext.Session.Set(CartSessionKey, cart);
        }

        // 1. Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCartItems();
            ViewBag.Total = cart.Sum(item => item.Product.Price * item.Quantity);
            return View(cart);
        }

        // 2. Thêm sản phẩm vào giỏ hàng
        public IActionResult AddToCart(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCartItems();
            var cartItem = cart.FirstOrDefault(item => item.Product.Id == id);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem { Product = product, Quantity = 1 });
            }

            SaveCartItems(cart);
            return RedirectToAction("Index");
        }

        // 3. Cập nhật số lượng sản phẩm
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            if (quantity <= 0)
            {
                return RedirectToAction("RemoveFromCart", new { id });
            }

            var cart = GetCartItems();
            var cartItem = cart.FirstOrDefault(item => item.Product.Id == id);

            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
                SaveCartItems(cart);
            }

            return RedirectToAction("Index");
        }

        // 4. Xóa sản phẩm khỏi giỏ hàng
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartItems();
            var cartItem = cart.FirstOrDefault(item => item.Product.Id == id);

            if (cartItem != null)
            {
                cart.Remove(cartItem);
                SaveCartItems(cart);
            }

            return RedirectToAction("Index");
        }

        // 5. Thanh toán (GET)
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(item => item.Product.Price * item.Quantity);
            return View(new CheckoutViewModel());
        }

        // 5. Thanh toán (POST)
        [HttpPost]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            var cart = GetCartItems();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                // Lưu thông tin đơn hàng và giỏ hàng vào TempData để hiển thị ở trang Success
                TempData["CustomerName"] = model.Name;
                TempData["CustomerPhone"] = model.Phone;
                TempData["CustomerAddress"] = model.Address;
                TempData["PaymentMethod"] = model.PaymentMethod;
                TempData["OrderTotal"] = cart.Sum(item => item.Product.Price * item.Quantity).ToString("#,##0") + " đ";

                // Xóa giỏ hàng sau khi đặt hàng thành công
                HttpContext.Session.Remove(CartSessionKey);

                return RedirectToAction("OrderSuccess");
            }

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(item => item.Product.Price * item.Quantity);
            return View(model);
        }

        // 6. Trang hoàn tất đơn hàng
        public IActionResult OrderSuccess()
        {
            if (TempData["CustomerName"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
    }
}
