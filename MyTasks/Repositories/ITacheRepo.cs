namespace MyTasks.Repositories
{
    public interface ITacheRepo
    {
        Task<IEnumerable<Tache>> GetTaches();
        Task<bool> Create(Tache tache);
        Task<bool> Update(Tache tache);
    }
}
