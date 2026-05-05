using appWPF.Data;
using appWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace appWPF.Repositories;

public class ServiceRepository(AppDbContext context)
{
    public ObservableCollection<Service> GetAll() => context.Services.Local.ToObservableCollection();

    public void Add(Service service)
    {
        context.Services.Add(service);
        context.SaveChanges();
    }

    public void Delete(Service service)
    {
        context.Services.Remove(service);
        context.SaveChanges();
    }

    public void SaveChanges()
    {
        context.SaveChanges();
    }
}
