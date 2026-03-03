using PCBuilder.Models;
using PCBuilder.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using ComponentModel = PCBuilder.Models.Component;

namespace PCBuilder.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly FileService fileService;
        private readonly CompatibilityService compatibilityService;

        public ObservableCollection<Processor> Processors { get; }
        public ObservableCollection<Motherboard> Motherboards { get; }
        public ObservableCollection<Ram> Rams { get; }
        public ObservableCollection<GraphicsCard> GraphicsCards { get; }
        public ObservableCollection<HardDrive> HardDrives { get; }

        private Processor? selectedProcessor;
        public Processor? SelectedProcessor
        {
            get => selectedProcessor;
            set
            {
                if (selectedProcessor == value)
                {
                    return;
                }

                selectedProcessor = value;
                OnPropertyChanged(nameof(SelectedProcessor));
                UpdateState();
            }
        }

        private Motherboard? selectedMotherboard;
        public Motherboard? SelectedMotherboard
        {
            get => selectedMotherboard;
            set
            {
                if (selectedMotherboard == value)
                {
                    return;
                }

                selectedMotherboard = value;
                OnPropertyChanged(nameof(SelectedMotherboard));
                UpdateState();
            }
        }

        private Ram? selectedRam;
        public Ram? SelectedRam
        {
            get => selectedRam;
            set
            {
                if (selectedRam == value)
                {
                    return;
                }

                selectedRam = value;
                OnPropertyChanged(nameof(SelectedRam));
                UpdateState();
            }
        }

        private GraphicsCard? selectedGraphicsCard;
        public GraphicsCard? SelectedGraphicsCard
        {
            get => selectedGraphicsCard;
            set
            {
                if (selectedGraphicsCard == value)
                {
                    return;
                }

                selectedGraphicsCard = value;
                OnPropertyChanged(nameof(SelectedGraphicsCard));
                UpdateState();
            }
        }

        private HardDrive? selectedHardDrive;
        public HardDrive? SelectedHardDrive
        {
            get => selectedHardDrive;
            set
            {
                if (selectedHardDrive == value)
                {
                    return;
                }

                selectedHardDrive = value;
                OnPropertyChanged(nameof(SelectedHardDrive));
                UpdateState();
            }
        }

        private float totalPrice;
        public float TotalPrice
        {
            get => totalPrice;
            private set
            {
                if (totalPrice == value)
                {
                    return;
                }

                totalPrice = value;
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        private string compatibilityStatus = "Select components";
        public string CompatibilityStatus
        {
            get => compatibilityStatus;
            private set
            {
                if (compatibilityStatus == value)
                {
                    return;
                }

                compatibilityStatus = value;
                OnPropertyChanged(nameof(CompatibilityStatus));
            }
        }

        public ICommand SaveCommand { get; }

        public MainViewModel()
        {
            fileService = new FileService();
            compatibilityService = new CompatibilityService();
            ComponentCatalog catalog = fileService.LoadCatalog();

            Processors = new ObservableCollection<Processor>(catalog.Processors);
            Motherboards = new ObservableCollection<Motherboard>(catalog.Motherboards);
            Rams = new ObservableCollection<Ram>(catalog.Rams);
            GraphicsCards = new ObservableCollection<GraphicsCard>(catalog.GraphicsCards);
            HardDrives = new ObservableCollection<HardDrive>(catalog.HardDrives);

            SaveCommand = new RelayCommand(_ => SaveConfiguration(), _ => CanSaveConfiguration());
            UpdateState();
        }

        private void UpdateState()
        {
            TotalPrice = (SelectedProcessor?.Price ?? 0)
                + (SelectedMotherboard?.Price ?? 0)
                + (SelectedRam?.Price ?? 0)
                + (SelectedGraphicsCard?.Price ?? 0)
                + (SelectedHardDrive?.Price ?? 0);

            CompatibilityStatus = BuildCompatibilityStatus();
            CommandManager.InvalidateRequerySuggested();
        }

        private string BuildCompatibilityStatus()
        {
            if (SelectedProcessor == null || SelectedMotherboard == null || SelectedRam == null)
            {
                return "Select CPU, motherboard and RAM";
            }

            if (!compatibilityService.IsProcessorCompatible(SelectedProcessor, SelectedMotherboard))
            {
                return "CPU and motherboard sockets are incompatible";
            }

            if (!compatibilityService.IsRamCompatible(SelectedRam, SelectedMotherboard))
            {
                return "RAM type or size is incompatible with motherboard";
            }

            return "Configuration is compatible";
        }

        private bool CanSaveConfiguration()
        {
            return SelectedProcessor != null
                && SelectedMotherboard != null
                && SelectedRam != null
                && SelectedGraphicsCard != null
                && SelectedHardDrive != null
                && compatibilityService.IsProcessorCompatible(SelectedProcessor, SelectedMotherboard)
                && compatibilityService.IsRamCompatible(SelectedRam, SelectedMotherboard);
        }

        private void SaveConfiguration()
        {
            List<ComponentModel> configuration = new List<ComponentModel>
            {
                SelectedProcessor!,
                SelectedMotherboard!,
                SelectedRam!,
                SelectedGraphicsCard!,
                SelectedHardDrive!
            };

            fileService.SaveConfiguration(configuration);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
