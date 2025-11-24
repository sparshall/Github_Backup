using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace EA.Mulesoft.Tests.Fakes
{
    public class FakeDatabaseFacade : DatabaseFacade
    {
        private readonly Mock<DatabaseFacade> _mockFacade = new Mock<DatabaseFacade>();

        public FakeDatabaseFacade(DbContext context)
            : base(context)
        {
        }

        public override async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await Task.Delay(1);
            return Mock.Of<IDbContextTransaction>();
        }

        public override async Task<bool> EnsureCreatedAsync(CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }

        public override async Task<bool> EnsureDeletedAsync(CancellationToken cancellationToken = default)
        {
            return await Task.FromResult(true);
        }

        public string GenerateCreateScript()
        {
            return "SELECT 1";
        }

        public IDbConnection GetDbConnection()
        {
            var dbConnection = new Mock<DbConnection>();
            dbConnection.Setup(x => x.ConnectionString).Returns("Server=test;Database=test;");

            var dbCommand = new Mock<DbCommand>();
            dbConnection.Setup(x => x.CreateCommand()).Returns(dbCommand.Object);

            return dbConnection.Object;
        }

        public bool IsSqlServer => false;

        public override string ProviderName => "Microsoft.EntityFrameworkCore.InMemory";
    }
}
