
namespace MyTasks.Repositories
{
    public class StatutRepo : IStatutRepo
    {
        public async Task<bool> Create(Statut statut)
        {
            using (var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "INSERT INTO Statut (Designation) VALUES (@Designation)";
                var result = await cnx.ExecuteAsync(query, new { statut.Designation });
                return result > 0;
            }
        }

        public async Task<bool> Delete(int id)
        {
            using (var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "DELETE FROM Statut WHERE Id = @Id";
                var result = await cnx.ExecuteAsync(query, new { Id = id });
                return result != 0;
            }
        }

        public async Task<IEnumerable<Statut>> GetStatut()
        {
            using (var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "SELECT * FROM Statut";
                return await cnx.QueryAsync<Statut>(query);
            }
        }

        public async Task<bool> Update(Statut statut)
        {
            using (var cnx = new Data.Data().GetConnection())
            {
                await cnx.OpenAsync();
                var query = "UPDATE Statut set Designation = @Designation WHERE Id = @Id";
                var result = await cnx.ExecuteAsync(query, new { statut.Designation, statut.Id });
                return result != 0;
            }
        }
    }
}
