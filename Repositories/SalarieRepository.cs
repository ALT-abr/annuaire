using appWPF.Data;
using appWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace appWPF.Repositories;

public class SalarieRepository(AppDbContext context)
{
    public ObservableCollection<Salarie> GetAll() => context.Salaries.Local.ToObservableCollection();

    public void Add(Salarie salarie)
    {
        context.Salaries.Add(salarie);
        context.SaveChanges();
    }

    public void Delete(Salarie salarie)
    {
        context.Salaries.Remove(salarie);
        context.SaveChanges();
    }

    public void SaveChanges()
    {
        context.SaveChanges();
    }

    public void ReloadAll()
    {
        context.ChangeTracker.Clear();
        context.Services.Load();
        context.Sites.Load();
        context.Salaries
            .Include(s => s.Service)
            .Include(s => s.Site)
            .Load();
    }

    public IEnumerable<Salarie> Search(string searchText)
    {
        var salaries = context.Salaries.Local;

        if (string.IsNullOrWhiteSpace(searchText))
        {
            return salaries;
        }

        var query = searchText.Trim();
        return salaries.Where(s =>
            s.Nom.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            s.Prenom.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            s.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            s.Fonction.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (s.Service?.Nom.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (s.Site?.Nom.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
            (s.Site?.Ville.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false));
    }
}
