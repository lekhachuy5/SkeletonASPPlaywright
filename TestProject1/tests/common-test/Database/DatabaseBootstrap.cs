
using BoDi;
using global::TestProject1.tests.common_test.Config;
using TechTalk.SpecFlow;
namespace TestProject1.tests.common_test.Database
{
    // common-test/Database/DatabaseBootstrap.cs


    [Binding]
    public class DatabaseBootstrap
    {
        private static DatabaseFixture? _db;

        [BeforeTestRun(Order = 0)]
        public static async Task BeforeAll(IObjectContainer container)
        {
            var settings = TestSettingsLoader.Load();    
            _db = new DatabaseFixture(settings);
            await _db.StartAsync();                       
            container.RegisterInstanceAs(_db);            
        }

        [AfterTestRun(Order = 1000)]
        public static async Task AfterAll()
        {
            if (_db is not null) await _db.DisposeAsync();
        }
    }

}
