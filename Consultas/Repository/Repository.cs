using Consultas.Models.Entities;

namespace Consultas.Repository
{
    public class Repository<T> where T : class
    {
        public Repository(Alumnos2Context context)
        {
            this.Context = context;
        }

        public Alumnos2Context Context { get; }

        public IEnumerable<T> GetAll()
        {
            return Context.Set<T>();
        }
        public T? Get(int id)
        {
            return Context.Set<T>().Find(id);
        }
        public void Add(T entity)
        {
            Context.Set<T>().Add(entity);
            Context.SaveChanges();
        }
        public void Delete(T entity)
        {
            Context.Set<T>().Remove(entity);
            Context.SaveChanges();
        }
        public void Update(T entity)
        {
            Context.Set<T>().Update(entity);
            Context.SaveChanges();
        }
    }

}
