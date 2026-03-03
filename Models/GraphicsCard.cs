namespace PCBuilder.Models
{
    public class GraphicsCard : Component
    {
        public int Memory { get; set; }

        public GraphicsCard()
        {
        }

        public GraphicsCard(string name, float price, string imageSrc, int memory)
            : base(name, price, imageSrc)
        {
            Memory = memory;
        }

        public override string ToString()
        {
            return Name + " (" + Memory + " GB)\nЦіна " + Price + "$";
        }
    }
}
