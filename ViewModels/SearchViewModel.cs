using appWPF.Models;
using appWPF.Repositories;
using appWPF.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace appWPF.ViewModels;

public class SearchViewModel : INotifyPropertyChanged
{
    private readonly SalarieRepository _repository;
    private readonly ServiceRepository _serviceRepository;
    private readonly SiteRepository _siteRepository;
    private readonly PdfService _pdfService;
    private readonly LogService _logService;
    private string _searchText = string.Empty;
    private string _siteFilter = string.Empty;
    private string _serviceFilter = string.Empty;
    private Salarie? _selectedSalarie;

    public ObservableCollection<Salarie> Results { get; } = [];
    public ObservableCollection<string> ServiceFilterOptions { get; } = [];
    public ObservableCollection<string> SiteFilterOptions { get; } = [];
    public ICommand SearchCommand { get; }
    public ICommand ClearFiltersCommand { get; }
    public ICommand InitializeCommand { get; }
    public ICommand ExportPdfCommand { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                RefreshResults();
            }
        }
    }

    public string SiteFilter
    {
        get => _siteFilter;
        set
        {
            if (SetProperty(ref _siteFilter, value))
            {
                RefreshResults();
            }
        }
    }

    public string ServiceFilter
    {
        get => _serviceFilter;
        set
        {
            if (SetProperty(ref _serviceFilter, value))
            {
                RefreshResults();
            }
        }
    }

    public Salarie? SelectedSalarie
    {
        get => _selectedSalarie;
        set => SetProperty(ref _selectedSalarie, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public SearchViewModel(
        SalarieRepository repository,
        ServiceRepository serviceRepository,
        SiteRepository siteRepository,
        PdfService pdfService,
        LogService logService)
    {
        _repository = repository;
        _serviceRepository = serviceRepository;
        _siteRepository = siteRepository;
        _pdfService = pdfService;
        _logService = logService;
        SearchCommand = new RelayCommand(RefreshResults);
        ClearFiltersCommand = new RelayCommand(ClearFilters);
        InitializeCommand = new RelayCommand(Initialize);
        ExportPdfCommand = new RelayCommand(ExportSelectedToPdf, () => SelectedSalarie is not null);
        RefreshResults();
    }

    public void RefreshResults()
    {
        RefreshFilterOptions();
        Results.Clear();
        foreach (var salarie in _repository.Search(SearchText).Where(MatchesAdvancedFilters))
        {
            Results.Add(salarie);
        }

        _logService.Write($"Recherche salaries : texte='{SearchText}', site='{SiteFilter}', service='{ServiceFilter}', resultats={Results.Count}");
    }

    private void ClearFilters()
    {
        SearchText = string.Empty;
        ServiceFilter = string.Empty;
        SiteFilter = string.Empty;
    }

    private void Initialize()
    {
        _repository.ReloadAll();
        RefreshResults();
    }

    private void RefreshFilterOptions()
    {
        RefreshOptions(ServiceFilterOptions, _serviceRepository.GetAll().Select(service => service.Nom));
        RefreshOptions(SiteFilterOptions, _siteRepository.GetAll().Select(site => site.Nom));
    }

    private static void RefreshOptions(ObservableCollection<string> target, IEnumerable<string> values)
    {
        var options = values
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value)
            .Prepend(string.Empty)
            .ToList();

        if (target.SequenceEqual(options))
        {
            return;
        }

        target.Clear();
        foreach (var option in options)
        {
            target.Add(option);
        }
    }

    private bool MatchesAdvancedFilters(Salarie salarie)
    {
        var matchesSite = string.IsNullOrWhiteSpace(SiteFilter) ||
            (salarie.Site?.Nom.Contains(SiteFilter, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (salarie.Site?.Ville.Contains(SiteFilter, StringComparison.OrdinalIgnoreCase) ?? false);

        var matchesService = string.IsNullOrWhiteSpace(ServiceFilter) ||
            (salarie.Service?.Nom.Contains(ServiceFilter, StringComparison.OrdinalIgnoreCase) ?? false);

        return matchesSite && matchesService;
    }

    private void ExportSelectedToPdf()
    {
        if (SelectedSalarie is null)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = $"fiche-{SelectedSalarie.Prenom}-{SelectedSalarie.Nom}.pdf"
        };

        if (dialog.ShowDialog() == true)
        {
            _pdfService.ExportSalarie(SelectedSalarie, dialog.FileName);
            _logService.Write($"Export PDF salarie : {SelectedSalarie.NomComplet}");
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
        if (propertyName == nameof(SelectedSalarie) && ExportPdfCommand is RelayCommand command)
        {
            command.RaiseCanExecuteChanged();
        }

        return true;
    }
}
