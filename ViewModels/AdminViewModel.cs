using appWPF.Models;
using appWPF.Repositories;
using appWPF.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace appWPF.ViewModels;

public class AdminViewModel : INotifyPropertyChanged
{
    private readonly SalarieRepository _salarieRepository;
    private readonly ServiceRepository _serviceRepository;
    private readonly SiteRepository _siteRepository;
    private readonly AuthService _authService;
    private readonly ApiService _apiService;
    private readonly LogService _logService;
    private readonly Action _afterDataChanged;
    private string _adminPassword = string.Empty;
    private string _statusMessage = "Administration verrouillee.";
    private string _salarieSearchText = string.Empty;
    private bool _isAdminAuthenticated;
    private Salarie? _selectedSalarie;
    private Service? _selectedService;
    private Site? _selectedSite;

    public ObservableCollection<Salarie> Salaries { get; }
    public ICollectionView SalariesView { get; }
    public ObservableCollection<Service> Services { get; }
    public ObservableCollection<Site> Sites { get; }
    public ICommand LoginCommand { get; }
    public ICommand LogoutCommand { get; }
    public ICommand AddSalarieCommand { get; }
    public ICommand DeleteSalarieCommand { get; }
    public ICommand AddServiceCommand { get; }
    public ICommand DeleteServiceCommand { get; }
    public ICommand AddSiteCommand { get; }
    public ICommand DeleteSiteCommand { get; }
    public ICommand ImportRandomUserCommand { get; }
    public ICommand SaveChangesCommand { get; }

    public string AdminPassword
    {
        get => _adminPassword;
        set => SetProperty(ref _adminPassword, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string SalarieSearchText
    {
        get => _salarieSearchText;
        set
        {
            if (SetProperty(ref _salarieSearchText, value))
            {
                SalariesView.Refresh();
            }
        }
    }

    public bool IsAdminAuthenticated
    {
        get => _isAdminAuthenticated;
        set
        {
            if (SetProperty(ref _isAdminAuthenticated, value))
            {
                RaiseCommandStates();
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AdminVisibility)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LoginVisibility)));
            }
        }
    }

    public Visibility AdminVisibility => IsAdminAuthenticated ? Visibility.Visible : Visibility.Collapsed;
    public Visibility LoginVisibility => IsAdminAuthenticated ? Visibility.Collapsed : Visibility.Visible;

    public Salarie? SelectedSalarie
    {
        get => _selectedSalarie;
        set
        {
            if (SetProperty(ref _selectedSalarie, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public Service? SelectedService
    {
        get => _selectedService;
        set
        {
            if (SetProperty(ref _selectedService, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public Site? SelectedSite
    {
        get => _selectedSite;
        set
        {
            if (SetProperty(ref _selectedSite, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public AdminViewModel(
        SalarieRepository salarieRepository,
        ServiceRepository serviceRepository,
        SiteRepository siteRepository,
        AuthService authService,
        ApiService apiService,
        LogService logService,
        Action afterDataChanged)
    {
        _salarieRepository = salarieRepository;
        _serviceRepository = serviceRepository;
        _siteRepository = siteRepository;
        _authService = authService;
        _apiService = apiService;
        _logService = logService;
        _afterDataChanged = afterDataChanged;

        Salaries = salarieRepository.GetAll();
        SalariesView = CollectionViewSource.GetDefaultView(Salaries);
        SalariesView.Filter = MatchesSalarieSearch;
        Services = serviceRepository.GetAll();
        Sites = siteRepository.GetAll();

        LoginCommand = new RelayCommand(Login);
        LogoutCommand = new RelayCommand(Logout, () => IsAdminAuthenticated);
        AddSalarieCommand = new RelayCommand(AddSalarie, () => IsAdminAuthenticated);
        DeleteSalarieCommand = new RelayCommand(DeleteSalarie, () => IsAdminAuthenticated);
        AddServiceCommand = new RelayCommand(AddService, () => IsAdminAuthenticated);
        DeleteServiceCommand = new RelayCommand(DeleteService, () => IsAdminAuthenticated && SelectedService is not null);
        AddSiteCommand = new RelayCommand(AddSite, () => IsAdminAuthenticated);
        DeleteSiteCommand = new RelayCommand(DeleteSite, () => IsAdminAuthenticated && SelectedSite is not null);
        ImportRandomUserCommand = new RelayCommand(async () => await ImportRandomUserAsync(), () => IsAdminAuthenticated);
        SaveChangesCommand = new RelayCommand(SaveChanges, () => IsAdminAuthenticated);
    }

    private void Login()
    {
        if (_authService.Login(AdminPassword))
        {
            IsAdminAuthenticated = true;
            AdminPassword = string.Empty;
            StatusMessage = "Mode administrateur active.";
            _logService.Write("Connexion administrateur reussie");
            return;
        }

        StatusMessage = "Mot de passe incorrect.";
        _logService.Write("Echec connexion administrateur");
    }

    private void Logout()
    {
        IsAdminAuthenticated = false;
        StatusMessage = "Administration verrouillee.";
        _logService.Write("Deconnexion administrateur");
    }

    private void AddSalarie()
    {
        var salarie = new Salarie
        {
            Prenom = "Nouveau",
            Nom = "Salarie",
            Email = "nouveau.salarie@example.fr",
            Telephone = "",
            Fonction = "Fonction",
            Service = Services.FirstOrDefault(),
            Site = Sites.FirstOrDefault()
        };

        _salarieRepository.Add(salarie);
        SelectedSalarie = salarie;
        DataChanged("Ajout salarie");
    }

    public void AddSalarieFromForm(Salarie salarie)
    {
        _salarieRepository.Add(salarie);
        SelectedSalarie = salarie;
        DataChanged("Ajout salarie");
    }

    private void DeleteSalarie()
    {
        var salariesToDelete = Salaries.Where(salarie => salarie.IsSelectedForDeletion).ToList();
        if (salariesToDelete.Count == 0 && SelectedSalarie is not null)
        {
            salariesToDelete.Add(SelectedSalarie);
        }

        if (salariesToDelete.Count == 0)
        {
            StatusMessage = "Selectionnez au moins un salarie a supprimer.";
            return;
        }

        foreach (var salarie in salariesToDelete)
        {
            _salarieRepository.Delete(salarie);
        }

        if (SelectedSalarie is not null && salariesToDelete.Contains(SelectedSalarie))
        {
            SelectedSalarie = null;
        }

        DataChanged(salariesToDelete.Count == 1 ? "Suppression salarie" : $"Suppression salaries ({salariesToDelete.Count})");
    }

    private bool MatchesSalarieSearch(object item)
    {
        if (item is not Salarie salarie || string.IsNullOrWhiteSpace(SalarieSearchText))
        {
            return true;
        }

        return salarie.Nom.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ||
            salarie.Prenom.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ||
            salarie.Email.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ||
            salarie.Telephone.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ||
            salarie.Fonction.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ||
            (salarie.Service?.Nom.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (salarie.Site?.Nom.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (salarie.Site?.Ville.Contains(SalarieSearchText, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    private void AddService()
    {
        var service = new Service { Nom = "Nouveau service" };
        _serviceRepository.Add(service);
        SelectedService = service;
        DataChanged("Ajout service");
    }

    private void DeleteService()
    {
        if (SelectedService is null)
        {
            return;
        }

        foreach (var salarie in Salaries.Where(s => s.Service == SelectedService))
        {
            salarie.Service = null;
        }

        _serviceRepository.Delete(SelectedService);
        SelectedService = null;
        DataChanged("Suppression service");
    }

    private void AddSite()
    {
        var site = new Site { Nom = "Nouveau site", Ville = "Ville" };
        _siteRepository.Add(site);
        SelectedSite = site;
        DataChanged("Ajout site");
    }

    private void DeleteSite()
    {
        if (SelectedSite is null)
        {
            return;
        }

        foreach (var salarie in Salaries.Where(s => s.Site == SelectedSite))
        {
            salarie.Site = null;
        }

        _siteRepository.Delete(SelectedSite);
        SelectedSite = null;
        DataChanged("Suppression site");
    }

    private async Task ImportRandomUserAsync()
    {
        try
        {
            var salarie = await _apiService.GetRandomSalarieAsync(Services.FirstOrDefault(), Sites.FirstOrDefault());
            if (salarie is null)
            {
                StatusMessage = "Import API impossible.";
                return;
            }

            _salarieRepository.Add(salarie);
            SelectedSalarie = salarie;
            DataChanged("Import RandomUser");
        }
        catch (Exception ex)
        {
            StatusMessage = "Erreur API RandomUser.";
            _logService.Write($"Erreur API RandomUser : {ex.Message}");
        }
    }

    private void DataChanged(string action)
    {
        StatusMessage = action;
        _logService.Write(action);
        _afterDataChanged();
    }

    private void RaiseCommandStates()
    {
        foreach (var command in new[]
        {
            LogoutCommand, AddSalarieCommand, DeleteSalarieCommand, AddServiceCommand,
            DeleteServiceCommand, AddSiteCommand, DeleteSiteCommand, ImportRandomUserCommand, SaveChangesCommand
        }.OfType<RelayCommand>())
        {
            command.RaiseCanExecuteChanged();
        }
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    private void SaveChanges()
    {
        _salarieRepository.SaveChanges();
        _serviceRepository.SaveChanges();
        _siteRepository.SaveChanges();
        DataChanged("Modifications enregistrees");
    }
}
