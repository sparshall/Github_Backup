using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Moq;

namespace EA.Mulesoft.Tests.Fakes
{
    public class FakeDbSet<TEntity> : DbSet<TEntity>
        where TEntity : class
    {
        private readonly Mock<DbSet<TEntity>> _mockDbSet = new Mock<DbSet<TEntity>>();
        private readonly IQueryable<TEntity> _singleResult;

        public FakeDbSet(TEntity value)
        {
            _singleResult = new List<TEntity> { value }.AsQueryable();

            _mockDbSet.As<IQueryable<TEntity>>().Setup(x => x.Provider).Returns(_singleResult.Provider);
            _mockDbSet.As<IQueryable<TEntity>>().Setup(m => m.Expression).Returns(_singleResult.Expression);
            _mockDbSet.As<IQueryable<TEntity>>().Setup(m => m.ElementType).Returns(_singleResult.ElementType);
            _mockDbSet.As<IQueryable<TEntity>>().Setup(m => m.GetEnumerator()).Returns(_singleResult.GetEnumerator());
        }

        public DbSet<TEntity> Object => _mockDbSet.Object;

        public override IEntityType EntityType => throw new NotImplementedException();

        public IQueryable<TEntity> AsNoTracking()
        {
            return _singleResult;
        }

        public override TEntity Find(params object[] keyValues)
        {
            return _singleResult.FirstOrDefault() ?? Mock.Of<TEntity>();
        }

        public override void RemoveRange(params TEntity[] entities)
        {
            return;
        }

        public override void RemoveRange(IEnumerable<TEntity> entities)
        {
            return;
        }
    }
}
