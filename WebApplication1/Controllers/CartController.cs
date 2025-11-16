using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CartController : Controller
    {
        ModelShopDBEntities1 db = new ModelShopDBEntities1();

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        public ActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(x => x.TotalPrice);
            return View(cart);
        }

        public ActionResult AddToCart(int id, int qty = 1)
        {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.ProductId == id);

            if (item == null)
                cart.Add(new CartItem { Product = product, Quantity = qty });
            else
                item.Quantity += qty;

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.ProductId == id);
            if (item != null) item.Quantity = quantity;

            return RedirectToAction("Index");
        }

        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.Product.ProductId == id);

            return RedirectToAction("Index");
        }
    }

}