using LiquorShop.DAL.Context;
using LiquorShop.Models;
using LiquorShop.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {


            List<Product> products = new List<Product>()
        {
            new Product()
            {
                Title = "Product 1",
             Discount = 10,
                Price = 10.99m,
                ImageUrl = "prod-1.jpg"
            },
            new Product()
            {
               Title = "Product 2",
             Discount = 30,
                Price = 19.99m,
                ImageUrl = "prod-3.jpg"
            },
            new Product()
            {
               Title = "Product 3",
                Discount = 20,
                Price = 5.99m,
                ImageUrl = "prod-2.jpg"
            }
        };
            List<Slider> sliders = new List<Slider>()
            {
                new Slider()
                {
                   Name = "Slider 1",
                    Description = "Description for slider 1",
                    ImageUrl = "person_2.jpg"
                },
                new Slider()
                {
                   Name= "Slider 2",
                    Description= "Description for slider 2",
                    ImageUrl = "person_1.jpg"
                },
                new Slider()
                {
                    Name = "Slider 3",
                    Description = "Description for slider 3",
                    ImageUrl = "person_3.jpg"
                }
            };
            //HomeVM homeVM = new HomeVM()
            //{
            //    Products = products,
            //    Sliders = sliders
            //};

            ViewBag.Sliders = sliders;
            ViewBag.Products = products;

            HomeVM vm = new HomeVM
            {
                Sliders = _context.Sliders.ToList(),
                Products = _context.Products.ToList()
            };
          
            return View(vm);

            _context.Products.AddRange(products);
            _context.Sliders.AddRange(sliders);
            _context.SaveChanges();
        }
    }

    
}
