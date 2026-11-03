namespace Core.Interfaces.Repository
{
    public interface IDbContext
    {
        public IDbContextTransaction BeginTransaction();
    } 
}
