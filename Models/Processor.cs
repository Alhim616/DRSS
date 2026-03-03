namespace PCBuilder.Models
{
    public class Processor : Component
    {
        public int Cores { get; set; }
        public float Frequency { get; set; }
        public int NumberOfStreams { get; set; }
        public string Socket { get; set; } = string.Empty;

        public Processor()
        {
        }

        public Processor(string name, float price, string imageSrc, int cores, int numberOfStreams, float frequency, string socket)
            : base(name, price, imageSrc)
        {
            Cores = cores;
            NumberOfStreams = numberOfStreams;
            Frequency = frequency;
            Socket = socket;
        }

        public override string ToString()
        {
            return Name + " (" + Cores + " ядер " + NumberOfStreams + " потоків)\n" +
                   "Сокет: " + Socket + "\nЧастота: " + Frequency + " ГГц\nЦіна " + Price + "$";
        }
    }
}
