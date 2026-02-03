namespace MyTasks.Repositories
{
    public interface IStatutRepo
    {
        Task<IEnumerable<Statut>> GetStatut();
        Task<bool> Create(Statut statut);
        Task<bool> Update(Statut statut);
        Task<bool> Delete(int id);
    }
}
