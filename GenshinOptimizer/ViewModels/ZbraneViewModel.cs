using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GenshinOptimizer.Models;
using GenshinOptimizer.Services;
using System.Collections.ObjectModel;

namespace GenshinOptimizer.ViewModels
{
    public partial class ZbraneViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        [ObservableProperty] private ObservableCollection<Zbran> _zbrane = new();
        [ObservableProperty] private Zbran?  _selectedZbran;
        [ObservableProperty] private string  _searchText   = "";
        [ObservableProperty] private string? _filterTyp    = null;
        [ObservableProperty] private int?    _filterVzacnost = null;
        [ObservableProperty] private bool    _isEditing    = false;
        [ObservableProperty] private string  _statusText   = "";

        // Edit fields
        [ObservableProperty] private string _editNazev   = "";
        [ObservableProperty] private string _editTyp     = "";
        [ObservableProperty] private int    _editVzacnost = 4;
        [ObservableProperty] private int    _editLvl     = 90;

        public List<string> ZbranTypy    { get; } = ["Sword", "Claymore", "Polearm", "Bow", "Catalyst"];
        public List<int>    VzacnostiList { get; } = [3, 4, 5];

        public ZbraneViewModel(DatabaseService db) => _db = db;

        public void Load()
        {
            try
            {
                var list = _db.GetZbrane(
                    FilterTyp is "Vše" or null ? null : FilterTyp,
                    FilterVzacnost == 0 ? null : FilterVzacnost,
                    string.IsNullOrWhiteSpace(SearchText) ? null : SearchText);
                Zbrane     = new ObservableCollection<Zbran>(list);
                StatusText = $"{list.Count} zbraní";
            }
            catch (Exception ex) { StatusText = $"Chyba: {ex.Message}"; }
        }

        partial void OnSearchTextChanged(string v)     => Load();
        partial void OnFilterTypChanged(string? v)     => Load();
        partial void OnFilterVzacnostChanged(int? v)   => Load();

        [RelayCommand]
        private void AddNew()
        {
            SelectedZbran = null;
            EditNazev    = "";
            EditTyp      = ZbranTypy[0];
            EditVzacnost = 4;
            EditLvl      = 90;
            IsEditing    = true;
        }

        [RelayCommand]
        private void EditSelected(Zbran? z)
        {
            if (z == null) return;
            SelectedZbran = z;
            EditNazev    = z.Nazev;
            EditTyp      = z.Typ;
            EditVzacnost = z.Vzacnost;
            EditLvl      = z.LvlZbrane;
            IsEditing    = true;
        }

        [RelayCommand]
        private void SaveEdit()
        {
            if (string.IsNullOrWhiteSpace(EditNazev))
            {
                StatusText = "Název nesmí být prázdný.";
                return;
            }
            try
            {
                var z = SelectedZbran ?? new Zbran();
                z.Nazev    = EditNazev;
                z.Typ      = EditTyp;
                z.Vzacnost = EditVzacnost;
                z.LvlZbrane= EditLvl;
                _db.UpsertZbran(z);
                IsEditing  = false;
                StatusText = "Zbraň uložena.";
                Load();
            }
            catch (Exception ex) { StatusText = $"Chyba: {ex.Message}"; }
        }

        [RelayCommand]
        private void CancelEdit() => IsEditing = false;

        [RelayCommand]
        private void DeleteZbran(Zbran? z)
        {
            if (z == null) return;
            try
            {
                _db.DeleteZbran(z.Id);
                Zbrane.Remove(z);
                StatusText = $"Zbraň {z.Nazev} smazána.";
            }
            catch (Exception ex) { StatusText = $"Chyba: {ex.Message}"; }
        }
    }
}
