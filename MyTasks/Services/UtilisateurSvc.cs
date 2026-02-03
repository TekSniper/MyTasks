namespace MyTasks.Services
{
    public class UtilisateurSvc : IUtilisateurSvc
    {
        private readonly IUtilisateurRepo _utilisateurRepo;
        public UtilisateurSvc(IUtilisateurRepo utilisateurRepo)
        {
            _utilisateurRepo = utilisateurRepo;
        }
        public async Task<IEnumerable<Utilisateur>> GetAllUsers()
        {
            return await _utilisateurRepo.GetUsers();
        }
        public async Task<bool> Authentification(string identifiant, string motDePasse)
        {
            var users = await _utilisateurRepo.GetUsers();
            var user = users.SingleOrDefault(u => u.Identifiant == identifiant && u.MotDePasse == motDePasse);
            if(user == null)
            {
                throw new Exception("Utilisateur non trouvé ou mot de passe incorrect.");
            }
            return true;
        }
        public async Task<bool> EstActif(string identifiant)
        {
            var users = await _utilisateurRepo.GetUsers();
            var user = users.SingleOrDefault(u => u.Identifiant == identifiant);
            var estVrai = false;
            if (user != null)
            {
                estVrai = user.EstActif;
            }
            return estVrai;
        }
        public async Task<bool> CreerUnCompte(Utilisateur utilisateur)
        {
            if(utilisateur.Nom == null || utilisateur.Prenom == null || utilisateur.Identifiant == null || utilisateur.MotDePasse == null)
            {
                throw new Exception("Tous les champs doivent être remplis.");
            }
            var creation = await _utilisateurRepo.Create(utilisateur);
            return creation;
        }
        public async Task<bool> ModifierMotDePasse(Utilisateur utilisateur)
        {
            if(utilisateur.Identifiant == null || utilisateur.MotDePasse == null)
            {
                throw new Exception("Tous les champs doivent être remplis.");
            }
            var miseAJour = await _utilisateurRepo.Update(utilisateur);
            return miseAJour;
        }
        public async Task<bool> Desactiver(int id)
        {
            if(id == 0)
            {
                throw new Exception("L'identifiant de l'utilisateur est invalide.");
            }
            if(!await _utilisateurRepo.UserActif(id))
            {
                throw new Exception("L'utilisateur est déjà désactivé.");
            }
            var users = await _utilisateurRepo.GetUsers();
            if(users.SingleOrDefault(u=>u.Id == id) == null)
            {
                throw new Exception("Utilisateur non trouvé.");
            }
            var desactivation = await _utilisateurRepo.Update(new Utilisateur
            {
                Id = id,
                EstActif = false
            });

            return desactivation;
        }
    }
}
