using appWPF.Models;
using Microsoft.EntityFrameworkCore;

namespace appWPF.Data;

public static class DbSeeder
{
    public static AppDbContext CreateSeededContext()
    {
        var context = new AppDbContext();
        context.Database.EnsureCreated(); //pour creer la base si elle n’existe pas

        if (!context.Services.Any())
        {
            Seed(context);
        }

        context.Services.Load();
        context.Sites.Load();
        context.Salaries
            .Include(s => s.Service)
            .Include(s => s.Site)
            .Load();

        return context;
    }

    private static void Seed(AppDbContext context)
    {
        var rh = new Service { Nom = "Ressources humaines" };
        var informatique = new Service { Nom = "Informatique" };
        var comptabilite = new Service { Nom = "Comptabilite" };

        var paris = new Site { Nom = "Siege", Ville = "Paris" };
        var lyon = new Site { Nom = "Agence Lyon", Ville = "Lyon" };

        context.Services.AddRange(rh, informatique, comptabilite);
        context.Sites.AddRange(paris, lyon);

        context.Salaries.AddRange(
            new Salarie { Prenom = "Alice", Nom = "Martin", Email = "alice.martin@example.fr", Telephone = "01 23 45 67 89", Fonction = "Chargee RH", Service = rh, Site = paris },
            new Salarie { Prenom = "Karim", Nom = "Benali", Email = "karim.benali@example.fr", Telephone = "04 12 34 56 78", Fonction = "Technicien support", Service = informatique, Site = lyon },
            new Salarie { Prenom = "Julie", Nom = "Durand", Email = "julie.durand@example.fr", Telephone = "01 98 76 54 32", Fonction = "Comptable", Service = comptabilite, Site = paris });

        context.SaveChanges();
    }
}
