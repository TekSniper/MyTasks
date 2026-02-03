namespace MyTasks.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Identifiant { get; set; } = string.Empty;
        public string MotDePasse { get; set; } = string.Empty;
        public bool EstActif { get; set; } = false;
    }
}
