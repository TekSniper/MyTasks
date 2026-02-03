namespace MyTasks.Services
{
    public interface IUtilisateurSvc
    {
        Task<bool>Authentification(string identifiant, string motDePasse);
        Task<IEnumerable<Utilisateur>> GetAllUsers();
        Task<bool> EstActif(string identifiant);
        Task<bool> CreerUnCompte(Utilisateur utilisateur);
        Task<bool> ModifierMotDePasse(Utilisateur utilisateur);
        Task<bool> Desactiver(int id);
    }
}
