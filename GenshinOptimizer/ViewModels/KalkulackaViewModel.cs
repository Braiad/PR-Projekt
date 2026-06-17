using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GenshinOptimizer.Models;
using GenshinOptimizer.Services;
using System.Collections.ObjectModel;

namespace GenshinOptimizer.ViewModels
{
    public partial class KalkulackaViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        [ObservableProperty] private ObservableCollection<Postava>        _postavy  = new();
        [ObservableProperty] private ObservableCollection<Zbran>          _zbrane   = new();
        [ObservableProperty] private ObservableCollection<ArtefaktovySet> _sety     = new();
        [ObservableProperty] private Postava?          _vybranáPostava;
        [ObservableProperty] private string            _priorita   = OptimizerService.PrioritaBurst;
        [ObservableProperty] private OptimalizaceVysledek? _vysledek;
        [ObservableProperty] private bool              _isCalculating = false;
        [ObservableProperty] private string            _statusText    = "";

        public List<string> Priority { get; } =
        [
            OptimizerService.PrioritaBurst,
            OptimizerService.PrioritaCrit,
            OptimizerService.PrioritaER,
            OptimizerService.PrioritaReakce,
        ];

        public KalkulackaViewModel(DatabaseService db) => _db = db;

        public void Load()
        {
            try
            {
                var postavy = _db.GetPostavy();
                Postavy = new ObservableCollection<Postava>(postavy);

                var zbrane = _db.GetZbrane();
                Zbrane = new ObservableCollection<Zbran>(zbrane);

                var sety = _db.GetArtefaktoveSety();
                Sety = new ObservableCollection<ArtefaktovySet>(sety);
            }
            catch (Exception ex) { StatusText = $"Chyba načítání: {ex.Message}"; }
        }

        [RelayCommand]
        private void Optimalizuj()
        {
            if (VybranáPostava == null)
            {
                StatusText = "Vyberte postavu.";
                return;
            }
            try
            {
                IsCalculating = true;
                Vysledek = OptimizerService.Optimalizuj(
                    VybranáPostava,
                    Zbrane.ToList(),
                    Sety.ToList(),
                    Priorita);
                StatusText = "Optimalizace dokončena.";
            }
            catch (Exception ex) { StatusText = $"Chyba: {ex.Message}"; }
            finally { IsCalculating = false; }
        }

        partial void OnVybranáPostavaChanged(Postava? value) => Vysledek = null;
        partial void OnPrioritaChanged(string value)         => Vysledek = null;
    }
}
