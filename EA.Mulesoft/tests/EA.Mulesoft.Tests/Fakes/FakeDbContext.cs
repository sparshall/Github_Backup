using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Moq;
using Moq.Language.Flow;

namespace EA.Mulesoft.Tests.Fakes
{
    public class FakeDbContext : DbContext
    {
        private readonly Mock<DbContext> _mockContext = new Mock<DbContext>();

        public DbContext Object => _mockContext.Object;

        public ISetup<DbContext> Setup(Expression<Action<DbContext>> expression) => _mockContext.Setup(expression);

        public ISetup<DbContext, TResult> Setup<TResult>(Expression<Func<DbContext, TResult>> expression) => _mockContext.Setup(expression);

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseInMemoryDatabase("FakeDbContext Test");
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public override void RemoveRange(params object[] entities)
        {
            base.RemoveRange(entities);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        public override DbSet<TEntity> Set<TEntity>()
        {
            // TODO: Figure out how to pass a test value into the set.
            var set = new FakeDbSet<TEntity>(null);

            return set.Object;
        }

        public override DatabaseFacade Database
        {
            get
            {
                return new FakeDatabaseFacade(this);
            }
        }
    }
}
