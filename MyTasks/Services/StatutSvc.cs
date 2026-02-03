namespace MyTasks.Services
{
    public class StatutSvc : IStatutSvc
    {
        private readonly IStatutRepo _statutRepo;
        public StatutSvc(IStatutRepo statutRepo)
        {
            _statutRepo = statutRepo;
        }
        public async Task<IEnumerable<Statut>> GetStatuts()
        {
            return await _statutRepo.GetStatut();
        }
        public async Task<bool> Create(Statut statut)
        {
            if (statut.Designation == null)
            {
                throw new Exception("Le nom du statut doit être renseigné.");
            }
            var creation = await _statutRepo.Create(statut);
            return creation;
        }
    }
}
