using appWPF.Data;
using appWPF.Repositories;
using appWPF.Services;

namespace appWPF.ViewModels;

public class MainViewModel
{
    public SearchViewModel Search { get; }
    public AdminViewModel Admin { get; }

    public MainViewModel()
    {
        var context = DbSeeder.CreateSeededContext();
        var logService = new LogService();
        var salarieRepository = new SalarieRepository(context);
        var serviceRepository = new ServiceRepository(context);
        var siteRepository = new SiteRepository(context);

        Search = new SearchViewModel(
            salarieRepository,
            serviceRepository,
            siteRepository,
            new PdfService(),
            logService);
        Admin = new AdminViewModel(
            salarieRepository,
            serviceRepository,
            siteRepository,
            new AuthService(),
            new ApiService(),
            logService,
            Search.RefreshResults);
    }
}
