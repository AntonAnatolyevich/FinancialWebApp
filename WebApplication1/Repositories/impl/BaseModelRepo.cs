using FinancialApp.Data;
using FinancialApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialApp.Repositories
{
    public class BaseModelRepo<TDbModel> : IBaseModelRepo<TDbModel> where TDbModel : BaseModel
    {
        private readonly ApplicationContext _context;

        public BaseModelRepo(ApplicationContext context)
        {
            _context = context;
        }

        public TDbModel Create(TDbModel model)
        {
            _context.Set<TDbModel>().Add(model);
            _context.SaveChanges();
            return model;
        }

        public void Delete(Guid id)
        {
            var toDelete = _context.Set<TDbModel>().FirstOrDefault(m => m.Id == id);
            if (toDelete != null)
            {
                _context.Set<TDbModel>().Remove(toDelete);
                _context.SaveChanges();
            }
        }

        public TDbModel Get(Guid id)
        {
            var query = _context.Set<TDbModel>().AsQueryable();
            
            if (typeof(TDbModel) == typeof(Wallet))
            {
                query = query.Include("Transactions");
            }
            
            return query.FirstOrDefault(m => m.Id == id);
        }

        public List<TDbModel> GetAll()
        {
            var query = _context.Set<TDbModel>().AsQueryable();
            
            if (typeof(TDbModel) == typeof(Wallet))
            {
                query = query.Include("Transactions");
            }
            
            return query.ToList();
        }

        public TDbModel Update(TDbModel model)
        {
            var toUpdate = _context.Set<TDbModel>().FirstOrDefault(m => m.Id == model.Id);
            if (toUpdate != null)
            {
                _context.Entry(toUpdate).CurrentValues.SetValues(model);
                _context.SaveChanges();
                return toUpdate;
            }
            throw new ArgumentException($"Entity with id {model.Id} not found");
        }
    }
}