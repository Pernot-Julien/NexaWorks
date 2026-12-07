using System.ComponentModel.DataAnnotations;
namespace NexaWorks.Models

{
    public class Systeme
    {
        [Key]
        public int IdSysteme { get; set; }

        public string NomSysteme { get; set; } = string.Empty;

        // Plusieurs versions peuvent être compatibles avec ce système
        public ICollection<VersionProduit> Versions { get; set; }
            = new List<VersionProduit>();

        // Plusieurs tickets peuvent concerner ce système
        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}
