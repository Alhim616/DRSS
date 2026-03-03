namespace PCBuilder.Models
{
    public class Component
    {
        public string Name { get; set; } = string.Empty;
        public float Price { get; set; }
        public string ImageSrc { get; set; } = string.Empty;

        public Component()
        {
        }

        public Component(string name, float price, string imageSrc)
        {
            Name = name;
            Price = price;
            ImageSrc = imageSrc;
        }
    }
}
