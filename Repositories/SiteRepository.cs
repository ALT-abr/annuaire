using appWPF.Data;
using appWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Data;

namespace appWPF.Repositories;

public class SiteRepository(AppDbContext context)
{
    public ObservableCollection<Site> GetAll() => context.Sites.Local.ToObservableCollection();

    public void Add(Site site)
    {
        var connection = context.Database.GetDbConnection();
        var shouldCloseConnection = connection.State != ConnectionState.Open;

        if (shouldCloseConnection)
        {
            connection.Open();
        }

        try
        {
            using var insertCommand = connection.CreateCommand();
            insertCommand.CommandText = """
                INSERT INTO Sites (Nom, Ville)
                VALUES ($nom, $ville);
                """;
            AddParameter(insertCommand, "$nom", site.Nom);
            AddParameter(insertCommand, "$ville", site.Ville);
            insertCommand.ExecuteNonQuery();

            using var idCommand = connection.CreateCommand();
            idCommand.CommandText = "SELECT last_insert_rowid();";  //pour recupere lid
            site.Id = Convert.ToInt32(idCommand.ExecuteScalar());  //
        }
        finally
        {
            if (shouldCloseConnection)
            {
                connection.Close();
            }
        }

        context.Sites.Attach(site);
    }

    public void Delete(Site site)
    {
        context.Database.ExecuteSqlRaw(
            "DELETE FROM Sites WHERE Id = {0}",
            site.Id);

        context.Entry(site).State = EntityState.Detached;
    }

    public void SaveChanges()
    {
        foreach (var site in context.Sites.Local)
        {
            context.Database.ExecuteSqlRaw(
                "UPDATE Sites SET Nom = {0}, Ville = {1} WHERE Id = {2}",
                site.Nom,
                site.Ville,
                site.Id);
        }
    }

    //pour éviter de répéter le code des paramètres SQL
    private static void AddParameter(IDbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}
