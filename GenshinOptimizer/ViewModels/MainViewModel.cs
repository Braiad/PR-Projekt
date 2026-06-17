using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GenshinOptimizer.Services;

namespace GenshinOptimizer.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public DatabaseService Db { get; } = new DatabaseService();

        [ObservableProperty] private object? _currentView;
        [ObservableProperty] private bool _isConnected;
        [ObservableProperty] private string _connectionStatus = "Připojování...";

        // Child ViewModels
        public PostavyViewModel PostavyVM  { get; }
        public ZbraneViewModel  ZbraneVM   { get; }
        public KalkulackaViewModel KalkulackaVM { get; }

        public MainViewModel()
        {
            PostavyVM    = new PostavyViewModel(Db, this);
            ZbraneVM     = new ZbraneViewModel(Db);
            KalkulackaVM = new KalkulackaViewModel(Db);

            TestConnection();
            ShowPostavy();
        }

        private void TestConnection()
        {
            IsConnected = Db.TestConnection();
            ConnectionStatus = IsConnected ? "✓ Připojeno k Oracle DB" : "✗ DB nedostupná";
        }

        [RelayCommand]
        public void ShowPostavy()
        {
            PostavyVM.Load();
            CurrentView = PostavyVM;
        }

        [RelayCommand]
        public void ShowZbrane()
        {
            ZbraneVM.Load();
            CurrentView = ZbraneVM;
        }

        [RelayCommand]
        public void ShowKalkulacka()
        {
            KalkulackaVM.Load();
            CurrentView = KalkulackaVM;
        }

        public void NavigateToDetail(int postavaId)
        {
            var detailVm = new DetailPostavyViewModel(Db, this, postavaId);
            CurrentView = detailVm;
        }
    }
}
