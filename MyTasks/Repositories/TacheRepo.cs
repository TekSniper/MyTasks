
namespace MyTasks.Repositories
{
    public class TacheRepo : ITacheRepo
    {
        public async Task<bool> Create(Tache tache)
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                var sql = "INSERT INTO Tache (titre, details, creepar, assignea, priorite, statutid, datelimite, datecreation) " +
                    "VALUES (@titre, @details, @creepar, @assignea, @priorite, @statutid, @datelimite, @datecreation)";
                var result = await cnx.ExecuteAsync(sql, tache);
                return result > 0;
            }
        }

        public async Task<IEnumerable<Tache>> GetTaches()
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                var sql = "SELECT * FROM Tache";
                return await cnx.QueryAsync<Tache>(sql);
            }
        }

        public async Task<bool> Update(Tache tache)
        {
            using(var cnx = new Data.Data().GetConnection())
            {
                var sql = "UPDATE Tache SET titre = @titre, details = @details, creepar = @creepar, assignea = @assignea, " +
                    "priorite = @priorite, statutid = @statutid, datelimite = @datelimite, datecreation = @datecreation " +
                    "WHERE Id = @Id";
                var result = await cnx.ExecuteAsync(sql, tache);
                return result != 0;
            }
        }
    }
}
