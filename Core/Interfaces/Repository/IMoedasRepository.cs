using Core.DTO;
using Core.Model;
using Core.Models;
using System.Data;

namespace Core.Interfaces.Repository
{
    public interface IMoedasRepository  : IRepository<Moeda>
    {  
        public Task<List<MoedaInfoDTO>> GetMoedasInfoAsync(); 

    }
}
