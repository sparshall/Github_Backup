using Microsoft.EntityFrameworkCore;

namespace wdsectowdexam.Data
{
    public class TINTDBContext : DbContext
    {
        public TINTDBContext(DbContextOptions<TINTDBContext> options)
      : base(options)
        {
        }

    }
}
