using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Xunit.Sdk;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace ObservationServiceTest;


public class ObservationFixture : IDisposable
{
    private ServiceProvider testapp;
    public ObservationFixture()
    {
        var builder = new ServiceCollection();
        builder.AddScoped<IObservationService, ObservationService>();
        builder.AddScoped<IPostRepository, PostRepository>();
        var sqliteDbPath = Path.Combine(AppContext.BaseDirectory, "ObsServiceTest.db");
        var connectionString = $"Data Source={sqliteDbPath}";   
        builder.AddDbContext<BisonDBContext>(options => options.UseSqlite(connectionString));

        testapp = builder.BuildServiceProvider();

        using (var scope = testapp.CreateScope())
        {
            var dbcontext = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
            dbcontext.Database.Migrate();
        }
    }

    public IServiceScope CreateScope()
    {
        var scope = testapp.CreateScope();
        //var dbcontext = scope.ServiceProvider.GetRequiredService<BisonDBContext>();
        return scope;   
    }
    
    public void Dispose()
    {
        
    }
}
public class ObservationServiceIntegrationTest : IDisposable 
{
    [Fact]
    public void Test()
    {

    }

    public void Dispose()
    {
        
        
    }
}
