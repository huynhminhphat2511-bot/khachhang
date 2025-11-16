using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class OrderController : Controller
    {
        ModelShopDBEntities1 db = new ModelShopDBEntities1();

        public ActionResult Checkout()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
                return RedirectToAction("Index", "Cart");

            var model = new CheckoutViewModel
            {
                CartItems = cart,
                TotalAmount = cart.Sum(x => x.TotalPrice)
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult Checkout(CheckoutViewModel model)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null) return RedirectToAction("Index", "Cart");

            var order = new Orders
            {
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Address = model.Address,
                Note = model.Note,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(x => x.TotalPrice),
                Status = "Chờ xử lý"
            };

            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cart)
            {
                db.OrderDetails.Add(new OrderDetails
                {
                    OrderId = order.OrderId,
                    ProductId = item.Product.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });
            }

            db.SaveChanges();
            Session["Cart"] = null;

            return RedirectToAction("Success");
        }

        public ActionResult Success()
        {
            return View();
        }
    }

}