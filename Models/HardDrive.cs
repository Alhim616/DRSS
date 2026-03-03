namespace PCBuilder.Models
{
    public class HardDrive : Component
    {
        public int Memory { get; set; }

        public HardDrive()
        {
        }

        public HardDrive(string name, float price, string imageSrc, int memory)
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
