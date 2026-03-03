using System.Collections.Generic;

namespace PCBuilder.Models
{
    public class ComponentCatalog
    {
        public List<Processor> Processors { get; set; } = new List<Processor>();
        public List<Motherboard> Motherboards { get; set; } = new List<Motherboard>();
        public List<Ram> Rams { get; set; } = new List<Ram>();
        public List<GraphicsCard> GraphicsCards { get; set; } = new List<GraphicsCard>();
        public List<HardDrive> HardDrives { get; set; } = new List<HardDrive>();
    }
}
