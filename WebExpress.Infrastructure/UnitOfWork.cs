
using WebExpress.Domane.Interface;
using WebExpress.Infrastructure.Data;

namespace WebExpress.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StepExpresDbContext _context;

        public UnitOfWork(StepExpresDbContext context)
        {
            _context = context;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
