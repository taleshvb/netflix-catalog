using System.Data;
using System.Data.SqlClient;
using Dapper;
using Netflix.Catalog.Functions.Models;

namespace Netflix.Catalog.Functions.Services
{
    public class SqlService
    {
        private readonly string _connectionString;
        public SqlService(string connectionString) => _connectionString = connectionString;

        private IDbConnection GetConnection() => new SqlConnection(_connectionString);

        public async Task<int> CreateCatalogAsync(CatalogItem item)
        {
            using var conn = GetConnection();
            var sql = @"INSERT INTO CatalogoNetflix (Titulo, Genero, Ano, Classificacao, Disponivel, UrlCapa)
                        VALUES (@Titulo, @Genero, @Ano, @Classificacao, @Disponivel, @UrlCapa);
                        SELECT CAST(SCOPE_IDENTITY() as int);";
            var id = await conn.QuerySingleAsync<int>(sql, item);
            return id;
        }

        public async Task<IEnumerable<CatalogItem>> ListAllAsync()
        {
            using var conn = GetConnection();
            var sql = "SELECT * FROM CatalogoNetflix ORDER BY Id DESC";
            return await conn.QueryAsync<CatalogItem>(sql);
        }

        public async Task<IEnumerable<CatalogItem>> FilterAsync(string? genero, int? ano)
        {
            using var conn = GetConnection();
            var sql = "SELECT * FROM CatalogoNetflix WHERE 1=1 ";
            if (!string.IsNullOrEmpty(genero)) sql += " AND Genero = @Genero ";
            if (ano.HasValue) sql += " AND Ano = @Ano ";
            return await conn.QueryAsync<CatalogItem>(sql, new { Genero = genero, Ano = ano });
        }

        public async Task<int> UpdateAsync(int id, CatalogItem item)
        {
            using var conn = GetConnection();
            var sql = @"UPDATE CatalogoNetflix SET Titulo=@Titulo, Genero=@Genero, Ano=@Ano, Classificacao=@Classificacao, Disponivel=@Disponivel, UrlCapa=@UrlCapa
                        WHERE Id = @Id";
            return await conn.ExecuteAsync(sql, new { item.Titulo, item.Genero, item.Ano, item.Classificacao, item.Disponivel, item.UrlCapa, Id = id });
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var conn = GetConnection();
            var sql = "DELETE FROM CatalogoNetflix WHERE Id = @Id";
            return await conn.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<CatalogItem?> GetByIdAsync(int id)
        {
            using var conn = GetConnection();
            var sql = "SELECT * FROM CatalogoNetflix WHERE Id = @Id";
            return await conn.QuerySingleOrDefaultAsync<CatalogItem>(sql, new { Id = id });
        }
    }
}
