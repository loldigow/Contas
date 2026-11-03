using Core.DTO;
using Core.Interfaces.Repository;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using NewSqlLiteDB.SQLiteModels;
using System.Runtime.CompilerServices;

namespace NewSqlLiteDB.Repository
{
    public class MoedasRepository : BaseRepository<MoedaLiteModel, Moeda>, IMoedasRepository
    {
        public MoedasRepository(SqlLiteDBContext dBContext) : base(dBContext)
        {
        }

        public async Task<List<Moeda>> GetMoedasAsync()
        {
            var moedas = await AllAsync();
            return moedas.ToList();
        }


        public async Task<List<MoedaInfoDTO>> GetMoedasInfoAsync()
        {
            var query = $@"SELECT 
M.Id AS {nameof(MoedaInfoDTO.IDMoeda)},
M.Name AS {nameof(MoedaInfoDTO.Name)},
(SELECT COUNT(1) FROM Lancamento l WHERE MoedaID = M.ID) AS {nameof(MoedaInfoDTO.QuantidadeLancamentos)},
COALESCE((SELECT SUM(L.VALOR) FROM Lancamento l WHERE MoedaID = M.ID),0)  AS {nameof(MoedaInfoDTO.Total)},
M.Simbolo as {nameof(MoedaInfoDTO.Simbolo)} 
FROM MOEDA M";

            var formatedString = FormattableStringFactory.Create(query);
            return await _dbContext.Database.SqlQuery<MoedaInfoDTO>(formatedString).ToListAsync();
        }  
    }
}
