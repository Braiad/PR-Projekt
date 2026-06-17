using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GenshinOptimizer.Models;
using GenshinOptimizer.Services;
using System.Collections.ObjectModel;

namespace GenshinOptimizer.ViewModels
{
    public partial class DetailPostavyViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly MainViewModel   _main;

        [ObservableProperty] private Postava?   _postava;
        [ObservableProperty] private bool       _isLoading = false;
        [ObservableProperty] private bool       _isEditing = false;
        [ObservableProperty] private string     _statusText = "";

        // Edit fields
        [ObservableProperty] private string  _editJmeno    = "";
        [ObservableProperty] private string  _editElement  = "";
        [ObservableProperty] private string  _editRole     = "";
        [ObservableProperty] private string  _editZbranTyp = "";
        [ObservableProperty] private string  _editRegion   = "";

        // Equipment assignment
        [ObservableProperty] private ObservableCollection<Zbran>         _dostupneZbrane  = new();
        [ObservableProperty] private ObservableCollection<ArtefaktovySet> _dostupneSety   = new();
        [ObservableProperty] private Zbran?          _vybranáZbran;
        [ObservableProperty] private ArtefaktovySet? _vybranySety;

        // Lookup lists
        public List<string> Elementy  { get; private set; } = new();
        public List<string> ZbranTypy { get; private set; } = new();
        public List<string> Regiony   { get; private set; } = new();

        private readonly int _postavaId;

        public DetailPostavyViewModel(DatabaseService db, MainViewModel main, int postavaId)
        {
            _db       = db;
            _main     = main;
            _postavaId = postavaId;
            Load();
        }

        private void Load()
        {
            try
            {
                IsLoading = true;
                Elementy  = _db.GetElementy();
                ZbranTypy = _db.GetTypyZbrani();
                Regiony   = _db.GetRegiony();

                OnPropertyChanged(nameof(Elementy));
                OnPropertyChanged(nameof(ZbranTypy));
                OnPropertyChanged(nameof(Regiony));

                var sety   = _db.GetArtefaktoveSety();
                DostupneSety = new ObservableCollection<ArtefaktovySet>(sety);

                if (_postavaId > 0)
                {
                    Postava = _db.GetPostavaDetail(_postavaId);
                    if (Postava != null)
                    {
                        var zbrane = _db.GetZbrane(Postava.ZbranTyp);
                        DostupneZbrane = new ObservableCollection<Zbran>(zbrane);

                        VybranáZbran = Postava.Zbran;
                        if (Postava.Vybaveni?.ZbranId != null)
                            VybranáZbran = DostupneZbrane
                                .FirstOrDefault(z => z.Id == Postava.Vybaveni.ZbranId);

                        SetEditFields();
                    }
                }
                else
                {
                    // New character
                    IsEditing = true;
                    Postava   = new Postava { Element = Elementy.FirstOrDefault() ?? "" };
                    var zbrane = _db.GetZbrane();
                    DostupneZbrane = new ObservableCollection<Zbran>(zbrane);
                }
            }
            catch (Exception ex) { StatusText = $"Chyba načítání: {ex.Message}"; }
            finally { IsLoading = false; }
        }

        private void SetEditFields()
        {
            if (Postava == null) return;
            EditJmeno    = Postava.Jmeno;
            EditElement  = Postava.Element;
            EditRole     = Postava.Role;
            EditZbranTyp = Postava.ZbranTyp;
            EditRegion   = Postava.Region;
        }

        [RelayCommand]
        private void StartEdit()
        {
            SetEditFields();
            IsEditing = true;
        }

        [RelayCommand]
        private void SaveEdit()
        {
            if (string.IsNullOrWhiteSpace(EditJmeno))
            {
                StatusText = "Jméno postavy nesmí být prázdné.";
                return;
            }
            try
            {
                var p = Postava ?? new Postava();
                p.Jmeno    = EditJmeno;
                p.Element  = EditElement;
                p.Role     = EditRole;
                p.ZbranTyp = EditZbranTyp;
                p.Region   = EditRegion;

                _db.UpsertPostava(p);

                // Save equipment
                if (_postavaId > 0 || p.Id > 0)
                {
                    var vyb = new VybaveniPostavy
                    {
                        PostavaId = p.Id > 0 ? p.Id : _postavaId,
                        ZbranId   = VybranáZbran?.Id
                    };
                    _db.SaveVybaveni(vyb);
                }

                IsEditing  = false;
                StatusText = "Uloženo.";
                Load();
            }
            catch (Exception ex) { StatusText = $"Chyba uložení: {ex.Message}"; }
        }

        [RelayCommand]
        private void CancelEdit()
        {
            if (_postavaId == 0)
                _main.ShowPostavy();
            else
            {
                SetEditFields();
                IsEditing = false;
            }
        }

        [RelayCommand]
        private void SaveEquipment()
        {
            if (Postava == null) return;
            try
            {
                var vyb = new VybaveniPostavy
                {
                    PostavaId = Postava.Id,
                    ZbranId   = VybranáZbran?.Id
                };
                _db.SaveVybaveni(vyb);
                StatusText = "Vybavení uloženo.";
            }
            catch (Exception ex) { StatusText = $"Chyba: {ex.Message}"; }
        }

        [RelayCommand]
        private void GoBack() => _main.ShowPostavy();

        partial void OnEditZbranTypChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var zbrane = _db.GetZbrane(value);
                DostupneZbrane = new ObservableCollection<Zbran>(zbrane);
            }
        }
    }
}
