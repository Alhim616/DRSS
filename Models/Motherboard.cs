namespace PCBuilder.Models
{
    public class Motherboard : Component
    {
        public string Socket { get; set; } = string.Empty;
        public string RamType { get; set; } = string.Empty;
        public int RamSlots { get; set; }

        public Motherboard()
        {
        }

        public Motherboard(string name, float price, string imageSrc, int ramSlots, string ramType, string socket)
            : base(name, price, imageSrc)
        {
            RamSlots = ramSlots;
            RamType = ramType;
            Socket = socket;
        }

        public override string ToString()
        {
            return Name + " (" + Socket + ")\nТип пам'яті: " + RamType + ", кількість слотів: " + RamSlots + "\nЦіна " + Price + "$";
        }
    }
}
