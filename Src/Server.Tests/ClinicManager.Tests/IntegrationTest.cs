using Funq;
using ServiceStack;
using NUnit.Framework;
using ClinicManager.ServiceInterface;
using ClinicManager.ServiceModel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceStack;
using ServiceStack.Data;
using ServiceStack.DataAnnotations;
using ServiceStack.OrmLite;
using ServiceStack.OrmLite.Sqlite;

namespace ClinicManager.Tests;

public class IntegrationTest
{
    const string BaseUri = "http://localhost:2000/";
    private readonly ServiceStackHost appHost;

    class AppHost : AppSelfHostBase
    {
        public AppHost() : base(nameof(IntegrationTest), typeof(MyServices).Assembly) { }

        public override void Configure(Container container)
        {
            // Use the same provider as production, but a test DB
            container.Register<IDbConnectionFactory>(new OrmLiteConnectionFactory(
                context.Configuration.GetConnectionString("DefaultConnection")
                ?? "DataSource=ClinicManager.db;Cache=Shared;Password=Password12!",
                SqliteOrmLiteDialectProvider.Instance));

            // Create tables fresh for the test run
            //using var db = container.Resolve<IDbConnectionFactory>().Open();
            //db.DropAndCreateTable<Patient>();   // replace with your models
            //db.DropAndCreateTable<Appointment>();
   
        }
    }

    public IntegrationTest()
    {
        appHost = new AppHost()
            .Init()
            .Start(BaseUri);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        appHost.Dispose();
        File.Delete("ClinicManager.db");
    }
    public IServiceClient CreateClient() => new JsonServiceClient(BaseUri);

    [Test]
    public void Can_call_Hello_Service()
    {
        var client = CreateClient();

        var response = client.Get(new Hello { Name = "World" });

        Assert.That(response.Result, Is.EqualTo("Hello, World!"));
    }
}
