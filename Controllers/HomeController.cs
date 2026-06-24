using Microsoft.AspNetCore.Mvc;
using TinyBliss.Models;

namespace TinyBliss.Controllers
{
    public class HomeController : Controller
    {
        // Home / Landing Page
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Products = new List<Product>
                {
                    new Product { Name = "Tint", Emoji = "🎨", Discount = "35% Off", Description = "A pop of color made for little smiles. Buildable, skin-friendly formula that's easy to wash off.", BgColor = "#FDE8E8" },
                    new Product { Name = "Blush", Emoji = "🌸", Discount = "40% Off", Description = "A gentle glow for playful cheeks. Light, skin-friendly color designed for everyone who glows.", BgColor = "#FFF3D6" },
                    new Product { Name = "Eyeshadow", Emoji = "✨", Discount = "30% Off", Description = "A dash of shimmer, a lot of imagination. Safe shimmer shades that are safe for skin and eyes.", BgColor = "#EDF5FF" }
                },
                SafetyFeatures = new List<SafetyFeature>
                {
                    new SafetyFeature { Icon = "🌿", Title = "Non-toxic Ingredients" },
                    new SafetyFeature { Icon = "🔬", Title = "Dermatologically Tested" },
                    new SafetyFeature { Icon = "🤲", Title = "Gentle on Sensitive Skin" },
                    new SafetyFeature { Icon = "🧽", Title = "Washes Off Easily" }
                },
                HowToSteps = new List<HowToStep>
                {
                    new HowToStep { Number = "01", Title = "Pick Your Favourite Colour", Description = "Choose from a blush, tint combo, or eyeshadow palette. Fun starts when you open the lid." },
                    new HowToStep { Number = "02", Title = "Tap, Dab & Create", Description = "Apply and blend with the soft applicator in the kit. Choose the look." },
                    new HowToStep { Number = "03", Title = "Wash Off & Reconnect", Description = "Washes off with gentle soap and water. Easy to repeat tomorrow!" }
                },
                FAQs = new List<FAQ>
                {
                    new FAQ { Question = "Is the tint safe for lips and skin?", Answer = "Yes, it's made with gentle, kid-safe ingredients. Fully non-toxic and dermatologist tested." },
                    new FAQ { Question = "Can the eyeshadow be washed off easily?", Answer = "Absolutely! All products wash off easily with gentle soap and water — no scrubbing needed." },
                    new FAQ { Question = "Is the blush suitable for sensitive skin?", Answer = "Yes! Our blush is specifically formulated to be gentle on sensitive skin. Tested by dermatologists." }
                },
                Testimonials = new List<Testimonial>
                {
                    new Testimonial { Name = "Priya Sharma", Email = "priya@example.com", Quote = "My daughter absolutely loves her Tiny Bliss set! She plays makeup every day and I don't worry at all — the formula is gentle and washes off easily. Best purchase this year.", Stars = 5 },
                    new Testimonial { Name = "Anjali Mehta", Email = "anjali@example.com", Quote = "Safe, fun, and beautifully packaged. My 6-year-old calls it her magic kit. Love the brand!", Stars = 5 },
                    new Testimonial { Name = "Sunita Rao", Email = "sunita@example.com", Quote = "Perfect birthday gift! The colors are vibrant yet safe. Will definitely buy again.", Stars = 5 }
                }
            };

            return View(model);
        }

        // Shop Page
        public IActionResult Shop()
        {
            return View();
        }

        // About Page
        public IActionResult About()
        {
            return View();
        }

        // Contact Page
        public IActionResult Contact()
        {
            return View();
        }

        // Safety Page
        public IActionResult Safety()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
