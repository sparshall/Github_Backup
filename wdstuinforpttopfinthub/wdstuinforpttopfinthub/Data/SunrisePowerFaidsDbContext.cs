using Microsoft.EntityFrameworkCore;
using wdstuinforpttopfinthub.Models;
using wdstuinforpttopfinthub.Services;

namespace wdstuinforpttopfinthub.Data
{
    public class SunrisePowerFaidsDbContext : DbContext
    {
        #region api

        public int TruncateTable<TEntity>() where TEntity : class
            => _truncator.TruncateTable<TEntity>();

        //public int SaveRange<TEntity>(IEnumerable<TEntity> items) where TEntity : class
        //    => _batchSaver.SaveEntities(items);

        //public int SaveRangeForDto<TDto, TEntity>(IEnumerable<TDto> items, Func<TDto, TEntity> itemFunc) where TDto : class where TEntity : class
        //    => _batchSaver.SaveDtosIntoEntities(items, itemFunc);

        #endregion api

        #region construction

        public SunrisePowerFaidsDbContext(DbContextOptions<SunrisePowerFaidsDbContext> options) : base(options)
        {
            _truncator = new DatabaseTableTruncator<SunrisePowerFaidsDbContext>(this);
            //_batchSaver = new DatabaseTableBatchSaver<SunrisePowerFaidsDbContext>(this);
        }
        private readonly IDatabaseTableTruncator<SunrisePowerFaidsDbContext> _truncator;
        //private readonly IDatabaseTableBatchSaver<SunrisePowerFaidsDbContext> _batchSaver;

        #endregion construction

        #region dbSets

        public DbSet<SunrisePowerFaidsOutputItem>INT1331_SupplementalStudentData{ get; set; }

        #endregion dbSets


    }
}
