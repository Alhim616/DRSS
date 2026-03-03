using PCBuilder.Models;

namespace PCBuilder.Services
{
    public class CompatibilityService
    {
        public bool IsProcessorCompatible(Processor cpu, Motherboard mb)
        {
            return cpu.Socket == mb.Socket;
        }

        public bool IsRamCompatible(Ram ram, Motherboard mb)
        {
            return ram.RamType == mb.RamType && ram.Memory <= mb.RamSlots * 16;
        }
    }
}