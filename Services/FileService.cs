using PCBuilder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PCBuilder.Services
{
    public class FileService
    {
        private readonly string filePath = "configurations.json";
        private readonly string catalogPath = Path.Combine("Resources", "components.json");
        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public ComponentCatalog LoadCatalog()
        {
            if (!File.Exists(catalogPath))
            {
                return new ComponentCatalog();
            }

            string json = File.ReadAllText(catalogPath);
            return JsonSerializer.Deserialize<ComponentCatalog>(json, jsonOptions) ?? new ComponentCatalog();
        }

        public void SaveConfiguration(List<Component> configuration)
        {
            List<List<Component>> allConfigs = LoadAllConfigurations();
            allConfigs.Add(configuration);

            List<List<ComponentData>> serialized = new List<List<ComponentData>>();
            foreach (List<Component> config in allConfigs)
            {
                List<ComponentData> item = new List<ComponentData>();
                foreach (Component component in config)
                {
                    item.Add(ToData(component));
                }
                serialized.Add(item);
            }

            string json = JsonSerializer.Serialize(serialized, jsonOptions);
            File.WriteAllText(filePath, json);
        }

        public List<List<Component>> LoadAllConfigurations()
        {
            if (!File.Exists(filePath))
                return new List<List<Component>>();

            string json = File.ReadAllText(filePath);
            List<List<ComponentData>>? serialized = JsonSerializer.Deserialize<List<List<ComponentData>>>(json, jsonOptions);
            if (serialized == null)
            {
                return new List<List<Component>>();
            }

            List<List<Component>> result = new List<List<Component>>();
            foreach (List<ComponentData> config in serialized)
            {
                List<Component> item = new List<Component>();
                foreach (ComponentData componentData in config)
                {
                    item.Add(FromData(componentData));
                }
                result.Add(item);
            }

            return result;
        }

        private static ComponentData ToData(Component component)
        {
            ComponentData data = new ComponentData
            {
                Name = component.Name,
                Price = component.Price,
                ImageSrc = component.ImageSrc
            };

            switch (component)
            {
                case Processor processor:
                    data.Type = nameof(Processor);
                    data.Cores = processor.Cores;
                    data.NumberOfStreams = processor.NumberOfStreams;
                    data.Frequency = processor.Frequency;
                    data.Socket = processor.Socket;
                    break;
                case Motherboard motherboard:
                    data.Type = nameof(Motherboard);
                    data.Socket = motherboard.Socket;
                    data.RamType = motherboard.RamType;
                    data.RamSlots = motherboard.RamSlots;
                    break;
                case Ram ram:
                    data.Type = nameof(Ram);
                    data.Memory = ram.Memory;
                    data.RamType = ram.RamType;
                    break;
                case GraphicsCard graphicsCard:
                    data.Type = nameof(GraphicsCard);
                    data.Memory = graphicsCard.Memory;
                    break;
                case HardDrive hardDrive:
                    data.Type = nameof(HardDrive);
                    data.Memory = hardDrive.Memory;
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported component type: {component.GetType().Name}");
            }

            return data;
        }

        private static Component FromData(ComponentData data)
        {
            return data.Type switch
            {
                nameof(Processor) => new Processor(data.Name, data.Price, data.ImageSrc, data.Cores ?? 0, data.NumberOfStreams ?? 0, data.Frequency ?? 0, data.Socket ?? string.Empty),
                nameof(Motherboard) => new Motherboard(data.Name, data.Price, data.ImageSrc, data.RamSlots ?? 0, data.RamType ?? string.Empty, data.Socket ?? string.Empty),
                nameof(Ram) => new Ram(data.Name, data.Price, data.ImageSrc, data.Memory ?? 0, data.RamType ?? string.Empty),
                nameof(GraphicsCard) => new GraphicsCard(data.Name, data.Price, data.ImageSrc, data.Memory ?? 0),
                nameof(HardDrive) => new HardDrive(data.Name, data.Price, data.ImageSrc, data.Memory ?? 0),
                _ => throw new InvalidOperationException($"Unknown component type in file: {data.Type}")
            };
        }

        private sealed class ComponentData
        {
            public string Type { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public float Price { get; set; }
            public string ImageSrc { get; set; } = string.Empty;
            public int? Cores { get; set; }
            public int? NumberOfStreams { get; set; }
            public float? Frequency { get; set; }
            public string? Socket { get; set; }
            public string? RamType { get; set; }
            public int? RamSlots { get; set; }
            public int? Memory { get; set; }
        }
    }
}
