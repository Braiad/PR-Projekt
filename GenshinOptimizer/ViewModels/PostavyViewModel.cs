using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GenshinOptimizer.Models;
using GenshinOptimizer.Services;
using System.Collections.ObjectModel;

namespace GenshinOptimizer.ViewModels
{
    public partial class PostavyViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly MainViewModel   _main;

        [ObservableProperty] private ObservableCollection<Postava> _postavy = new();
        [ObservableProperty] private string  _searchText    = "";
        [ObservableProperty] private string? _filterElement = null;
        [ObservableProperty] private string? _filterRole    = null;
        [ObservableProperty] private bool    _isLoading     = false;
        [ObservableProperty] private string  _statusText    = "";

        public List<string> Elementy    { get; private set; } = new();
        public List<string> Role        { get; } = ["Vše", "DPS", "SUB", "SUP"];

        public PostavyViewModel(DatabaseService db, MainViewModel main)
        {
            _db   = db;
            _main = main;
        }

        public void Load()
        {
            try
            {
                IsLoading = true;
                Elementy  = ["Vše", .. _db.GetElementy()];
                OnPropertyChanged(nameof(Elementy));
                ApplyFilter();
            }
            catch (Exception ex)
            {
                StatusText = $"Chyba: {ex.Message}";
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        private void ApplyFilter()
        {
            try
            {
                string? el   = FilterElement is null or "Vše" ? null : FilterElement;
                string? role = FilterRole    is null or "Vše" ? null : FilterRole;
                string? srch = string.IsNullOrWhiteSpace(SearchText) ? null : SearchText;

                var result = _db.GetPostavy(el, role, srch);
                Postavy    = new ObservableCollection<Postava>(result);
                StatusText = $"{result.Count} postav nalezeno";
            }
            catch (Exception ex)
            {
                StatusText = $"Chyba: {ex.Message}";
            }
        }

        partial void OnSearchTextChanged(string value)    => ApplyFilter();
        partial void OnFilterElementChanged(string? value) => ApplyFilter();
        partial void OnFilterRoleChanged(string? value)    => ApplyFilter();

        [RelayCommand]
        private void OpenDetail(Postava? p)
        {
            if (p != null) _main.NavigateToDetail(p.Id);
        }

        [RelayCommand]
        private void DeletePostava(Postava? p)
        {
            if (p == null) return;
            try
            {
                _db.DeletePostava(p.Id);
                Postavy.Remove(p);
                StatusText = $"Postava {p.Jmeno} smazána.";
            }
            catch (Exception ex)
            {
                StatusText = $"Chyba při mazání: {ex.Message}";
            }
        }

        [RelayCommand]
        private void AddNew()
        {
            var detailVm = new DetailPostavyViewModel(_db, _main, 0);
            _main.CurrentView = detailVm;
        }
    }
}
