namespace TinyBliss.Models
{
    public class HomeViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<SafetyFeature> SafetyFeatures { get; set; } = new();
        public List<HowToStep> HowToSteps { get; set; } = new();
        public List<FAQ> FAQs { get; set; } = new();
        public List<Testimonial> Testimonials { get; set; } = new();
    }

    public class Product
    {
        public string Name { get; set; } = "";
        public string Emoji { get; set; } = "";
        public string Discount { get; set; } = "";
        public string Description { get; set; } = "";
        public string BgColor { get; set; } = "#fff";
    }

    public class SafetyFeature
    {
        public string Icon { get; set; } = "";
        public string Title { get; set; } = "";
    }

    public class HowToStep
    {
        public string Number { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public class FAQ
    {
        public string Question { get; set; } = "";
        public string Answer { get; set; } = "";
    }

    public class Testimonial
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Quote { get; set; } = "";
        public int Stars { get; set; } = 5;
    }
}
