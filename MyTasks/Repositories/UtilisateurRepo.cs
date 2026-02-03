namespace MyTasks.Repositories
{
    public class UtilisateurRepo : IUtilisateurRepo
    {
        public async Task<bool> Create(Utilisateur utilisateur)
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "INSERT INTO Utilisateur (Nom, Prenom, Identifiant, MotDePasse, EstActif) " +
                            "VALUES (@Nom, @Prenom, @Identifiant, @MotDePasse, @EstActif)";
                var result = await cnx.ExecuteAsync(query, utilisateur);
                return result > 0;
            }
        }
        public async Task<IEnumerable<Utilisateur>> GetUsers()
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "SELECT * FROM Utilisateur";
                return await cnx.QueryAsync<Utilisateur>(query);
            }
        }
        public async Task<bool> Update(Utilisateur utilisateur)
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "UPDATE Utilisateur SET Nom = @Nom, Prenom = @Prenom, Identifiant = @Identifiant, " +
                            "MotDePasse = @MotDePasse, EstActif = @EstActif WHERE Id = @Id";
                var result = cnx.ExecuteAsync(query, utilisateur);
                return await result != 0;
            }
        }
        public async Task<bool> UserActif(int id)
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "select estactif from utilisateur WHERE Id = @Id";
                var result = await cnx.QueryFirstOrDefaultAsync(query, new { Id = id });
                return result != 0;
            }
        }
    }
}
