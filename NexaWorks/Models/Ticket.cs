namespace NexaWorks.Models
{
    public class Ticket
    {
        public int IdTicket { get; set; }

        public DateTime DateCreation { get; set; }

        public DateTime? DateResolution { get; set; }

        public string Statut { get; set; } = string.Empty;

        public string Probleme { get; set; } = string.Empty;

        public string? Resolution { get; set; }
    }
}
