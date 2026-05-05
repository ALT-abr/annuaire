using appWPF.Data;
using appWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace appWPF.Repositories;

public class SiteRepository(AppDbContext context)
{
    public ObservableCollection<Site> GetAll() => context.Sites.Local.ToObservableCollection();

    public void Add(Site site)
    {
        context.Sites.Add(site);
        context.SaveChanges();
    }

    public void Delete(Site site)
    {
        context.Sites.Remove(site);
        context.SaveChanges();
    }

    public void SaveChanges()
    {
        context.SaveChanges();
    }
}
