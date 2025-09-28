using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Playwright;
using TechTalk.SpecFlow;
using TestProject1.tests.common_test.Database;
namespace TestProject1.tests.common_test.Hooks
{

    [Binding]
    public class GlobalHooks
    {
        private readonly DatabaseFixture _db;

        public GlobalHooks(DatabaseFixture db)
        {
            _db = db;
        }

        [BeforeScenario("@container",Order = 0)]
        public async Task ResetDb()
        {
            await _db.ResetAsync();
        }
    }


}
