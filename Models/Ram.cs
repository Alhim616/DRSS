namespace PCBuilder.Models
{
    public class Ram : Component
    {
        public int Memory { get; set; }
        public string RamType { get; set; } = string.Empty;

        public Ram()
        {
        }

        public Ram(string name, float price, string imageSrc, int memory, string ramType)
            : base(name, price, imageSrc)
        {
            Memory = memory;
            RamType = ramType;
        }

        public override string ToString()
        {
            return Name + " (" + Memory + " GB " + RamType + ")\nЦіна " + Price + "$";
        }
    }
}
