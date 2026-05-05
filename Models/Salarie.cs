using System.ComponentModel.DataAnnotations.Schema;

namespace appWPF.Models;

public class Salarie
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Fonction { get; set; } = string.Empty;
    public Service? Service { get; set; }
    public Site? Site { get; set; }

    [NotMapped]
    public bool IsSelectedForDeletion { get; set; }

    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
