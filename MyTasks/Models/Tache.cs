namespace MyTasks.Models
{
    public class Tache
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string CreePar { get; set; } = string.Empty;
        public string AssigneA { get; set; } = string.Empty;
        public string Priorite { get; set; } = string.Empty;
        public int StatutId { get; set; }
        public DateOnly DateLimite { get; set; }
        public DateOnly DateCreation { get; set; }

    }
}
