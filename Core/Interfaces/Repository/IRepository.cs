namespace Core.Interfaces.Repository
{
    public interface IRepository<Entity> where Entity : class
    {
        Entity Get(string id);
        Task<Entity> GetAsync(string id);

        IList<Entity> All();
        Task<IList<Entity>> AllAsync();

        void Save(Entity entity);
        Task SaveAsync(Entity entity);

        void Update(Entity entity);
        Task UpdateAsync(Entity entity);

        void Delete(string id);
        Task DeleteAsync(string id);

    }
}
