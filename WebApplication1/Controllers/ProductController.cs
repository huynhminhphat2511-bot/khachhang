using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        ModelShopDBEntities1 db = new ModelShopDBEntities1();

        // Danh sách sản phẩm
        public ActionResult Index(int? categoryId)
        {
            var products = db.Products.AsQueryable();

            if (categoryId != null)
                products = products.Where(p => p.CategoryId == categoryId);

            ViewBag.Categories = db.Categories.ToList();

            return View(products.ToList());
        }

        // Chi tiết sản phẩm
        public ActionResult Details(int id)
        {
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();

            var related = db.Products
                .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id)
                .Take(4).ToList();

            ViewBag.Related = related;

            return View(product);
        }

        // Tìm kiếm
        public ActionResult Search(string keyword)
        {
            var products = db.Products
                .Where(x => x.Name.Contains(keyword))
                .ToList();

            ViewBag.Keyword = keyword;
            return View("Index", products);
        }
    }

}