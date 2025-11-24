# EA.Mulesoft

NuGet package for integrating with Mulesoft Endpoints and marshaling common API operations across DRA implementations.

This .nupkg version of EA.Mulesoft is: 5.8.0

Confluence:(https://confluence.wustl.edu/pages/viewpage.action?pageId=237837108)

## Configuration

Register the services in your `Startup.cs` like so:

```csharp
    services.AddMulesoft();
```
Add required configuration to your `appSettings.json` file. An example of the JSON schema follows:
```json
  "KeyVault": {
    "keyVaultUrl": "keyvaulturl",
    "authorization": {
      "clientId": "clientId",
      "secret": "secret",
      "tenantid":"tenantid"
    }
  },
  "Mulesoft": {
    "baseUrlKey": "MSNuGetBaseUrl",
    "failedRequestRetryAttempts": "@@FailedRequestRetryAttempts@@",
    "queryStringListSize": "@@QueryStringListSize@@",
    "scopeKey": "MSNuGetScope",
    "authorization": {
      "authorityKey": "MSNuGetAuthority",
      "clientIdKey": "MSNuGetClientId",
      "secretKey": "MSNuGetClientSecret"
    }
  }
```
**Note:** as of version 5.3.0, the spelling of "tenantid" was corrected in the KeyVault configuration.
**Note:** clientId, secret, and scope keys listed above are for demo purposes only. You will need to get the appropriate access ClientId, Secret, and Scope Keys setup in the KeyVault for your DRA.

## Usage

- `IAcademicAffiliateProvider` : Service provider class exposing API operations for academic affiliate endpoints. Inject this where needed.
- `IAcademicUnitProvider` : Service provider class exposing API operations for academic unit endpoints. Inject this where needed.
- `IFinancialProvider` : Service provider class exposing API operations for financial (ISD, journals) endpoints. Inject this where needed.
- `ILocationProvider`: Service provider class exposing API operations for location (building, room, etc) endpoints. Inject this where needed.
- `IPersonProvider` : Service provider class exposing API operations for person ID (and potentially picklist) endpoints. Inject this where needed.
- `IOrganizationProvider` : Service provider class exposing API operations for organizations and cost center hierarchy endpoints. Inject this where needed.
- `IStudentProvider` : Service provider class exposing API operations for student endpoints. Inject this where needed.
- `ISupplierProvider` : Service provider class exposing API operations for supplier endpoints. Inject this where needed.
- `IWorkerProvider` : Service provider class exposing API operations for worker endpoints. Inject this where needed.
- `IAthleticTeamProvider` : Service provider class exposing API operations for athletic team endpoints. Inject this where needed.

**Correlation IDs**

In order to make more robust and informative logging in Mulesoft and to ease troubleshooting of Splunk messages and integration issues, the DRA correlation ID can be passed into all providers using a common method named `SetCorrelationId(string)`. This method sets the correlation ID on a singleton instance that will be used throughout the lifecycle of the provider class instance. An example follows:
```csharp
public class DRA1 : IRunnable
{
    private readonly ISupplierProvider _supplierProvider;
    public DRA1(ISupplierProvider supplierProvider)
    {
        _supplierProvider = supplierProvider;
    }
    public Task RunAsync(ITask currentTask, CancellationToken cancellationToken)
    {
        var correlationId = currentTask.TaskStatus.LastRunId;
        var DRAId = _draTaskOptions.TaskID;

        _supplierProvider.SetCorrelationId(correlationId);

        // Do work...correlation ID will be sent to Mulesoft API as custom HTTP header.
        var supplier = _supplierProvider.GetSupplierBySupplierIdAsync("supplierId").GetAwaiter().GetResult();
    }
}
```

**Database Operations**

For time-consuming and/or bulk operations, worker methods may accept a database context parameter through which results can be saved (and essentially streamed) directly to a database using the canonical data model (`Mulesoft.Models.Domain`). This requires the implementation to perform a few foundational steps prior to use. An example (Worker) follows:

[IntDbContext.cs](https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/sample/EA.Mulesoft.Sample/Data/IntDbContext.cs)
```csharp
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;

public class IntDbContext : DbContext
{
    public IntDbContext(DbContextOptions<IntDbContext> options) : base(options) { }

    public DbSet<AcademicAffiliate> AcademicAffiliates { get; set; }
    public DbSet<AcademicUnit> AcademicUnits { get; set; }
    public DbSet<CostCenterHierarchy> CostCenterHierarchies { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<SupplierPayment> SupplierPayments { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Worker> Workers { get; set; }
}
```
[Startup.cs](https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/sample/EA.Mulesoft.Sample/Startup.cs)
```csharp
using EA.Mulesoft.Extensions;
using EA.Mulesoft.Sample.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services
            .AddMulesoft()
            // Pooling allows contexts to be instantiated and disposed in scope, rather than reusing a singleton that may result in collisions.
            .AddDbContextPool<IntDbContext>(options =>
            {
                options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=sample;Integrated Security=True;");
#if DEBUG
                options.EnableSensitiveDataLogging(true);
#endif
            });
    }

    public void Configure(IApplicationBuilder app, IHostingEnvironment env, IntDbContext dbContext)
    {
        dbContext.Database.EnsureCreated();
    }
}
```
[WorkerController.cs](https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/sample/EA.Mulesoft.Sample/Controllers/WorkerController.cs)
```csharp
[HttpGet]
public async Task<IActionResult> GetToDatabase(WorkerRequestOptions options, IntDbContext context)
{
    var result = await _workerProvider.GetWorkersAsync(options, context);

    return Ok(result);
}
```

**Asynchronous Callbacks**

In order to provide feedback and added value to the API operations, some worker methods may accept a callback delegate. This delegate is an `Action` instance that accepts no parameters and returns no value. It is invoked during loop iterations and may look like the following example:
```csharp
[HttpGet]
public async Task<IActionResult> GetToDatabase(WorkerRequestOptions options, IntDbContext context)
{
    var result = await _workerProvider.GetWorkersAsync(options, context, GetWorkersCallback);

    return Ok(result);
}
This method uses the new GetFutureWorkersAsync method which uses a future hire date as a parameter in the request query string.
By default the FutureHireDateDays is set to 90.
By default boolean value resetSchema is set to true, as most requests need a clean schema.
UseBulkEndpoint is also set to false as the bulk endpoint does not support the future hire date query string parameter.
[HttpGet]
public async Task<IActionResult> GetToDatabase(WorkerRequestOptions options, IntDbContext context)
{
    var result = await _workerProvider.GetFutureWorkersAsync(options, context, GetWorkersCallback, resetSchema);

    return Ok(result);
}

private void GetWorkersCallback()
{
    _logger.LogInformation("This is a callback delegate!");
}
```

**Special Note On Locations**

The Location endpoints can operate independently - i.e., fetching only buildings, only floors, or only rooms - but if it's necessary to fetch all Location entities concurrently it's important to note that `Building` is the root entity from which all data should be fetched. Use the `includeHierarchy` parameter to ensure schema maintenance is performed properly and that all entities are saved to the supplied `DbContext`. The following example illustrates this use case:
```csharp
[HttpGet]
public async Task<IActionResult> GetBuildingsWithHierarchy()
{
    // Note the use of a true value for "includeHierarchy" here. This fills all entities with a single method call.
    var result = await _locationProvider.GetBuildingsAsync(_intDbContext, includeHierarchy: true);
    if (result <= 0)
    {
        // Failed! Do something!
    }
    return Ok(result);
}
```
The `resetSchema` parameter can be used to make independent calls without reseting the schema, as in the following example.
```csharp
[HttpGet]
public async Task<IActionResult> GetBuildingsWithHierarchy()
{
    // In the first call, the schema is reset since the "resetSchema" parameter is by default true.
    var result = await _locationProvider.GetRoomsAsync(_intDbContext);

    // In the second call, "resetSchema" parameter is set to false. This prevents the second call from resetting the schema and loss of data.
    var result2 = await _locationProvider.GetBuildingsAsync(_intDbContext, resetSchema: false);
}
```

## Version Control

EA.Mulesoft.csproj contains a <Version></Version> tag within the <PropertyGroup>
It follows standard Semantic Versioning (SemVer) of:
major.minor.patch-tag.# (for example - 1.0.7-RC.4)

The developer is responsible for bumping the version number in whatever fashion is necessary:
- During development, the developer bumps whatever major/minor/patch number qualifies, and then adds -RC.1
- The developer continues iterating through -RC.#s as many commits as necessary until development is complete.
- Once the final -RC.# has been tested in a DRA in both the dev and test environments, the NuGet package can move to offical release.
- At this time, the developer performs one final change on their branch, to remove the -RC.# tag, leaving only the new major.minor.patch version.

***IMPORTANT***
- **ALL -RC.# TAGS ARE PROMOTED FROM FEATURE BRANCH TO THE DEVELOP BRANCH**
    - There is CI/CD automation in place to automatically deploy the -RC.# tag versions of the NuGet package
- **ALL OFFICIAL RELEASE VERSIONS ARE PROMOTED FROM THE DEVELOP BRANCH TO THE MAIN BRANCH**
    - The developer makes one final alteration on their feature branch, dropping the -RC.# tag
    - The developer follows the process and merges this change from their feature branch to the develop branch
    - The CI/CD automation from a merge to develop will run and result in failing the RC validation
    - The developer then creates another Pull Request from develop to main
    - There is CI/CD automation in place to deploy the official release version of the NuGet package after a review of the pull request

    
