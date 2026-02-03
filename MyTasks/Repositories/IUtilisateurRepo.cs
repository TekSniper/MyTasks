namespace MyTasks.Repositories
{
    public interface IUtilisateurRepo
    {
        Task<bool> Create(Utilisateur utilisateur);
        Task<IEnumerable<Utilisateur>> GetUsers();
        Task<bool> Update(Utilisateur utilisateur);
        Task<bool> UserActif(int id);
    }
}
