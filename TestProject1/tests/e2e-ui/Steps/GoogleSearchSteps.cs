using DocumentFormat.OpenXml.Spreadsheet;
using FluentAssertions;
using Microsoft.Playwright;
using Npgsql;
using TechTalk.SpecFlow;
using TestProject1.tests.common_test.Database;
using TestProject1.tests.common_test.Utils;


namespace TestProject1.tests.e2e_ui.Steps
{
    [Binding]
    public class GoogleSearchSteps
    {
        private ExcelTestData? _excel;
        private readonly DatabaseFixture _db;
        private string _excelPath = "";
        private string _sheet = "Sheet1";
        private string _searchText = "";
        private IBrowserContext _context = default!;
        private IPage _page = default!;



        public GoogleSearchSteps(DatabaseFixture db)
        {
            _db = db;
        }

        [Given(@"I load Excel ""(.*)""")]
        public void GivenILoadExcel(string path)
        {
            _excelPath = PathHelper.ResolvePath(path);
            Console.WriteLine($"[Excel] Loaded: {_excelPath}");

        }

        [Given(@"I take the search text for ""(.*)"" from sheet ""(.*)""")]
        public void GivenITakeTextByTc(string tc, string sheet)
        {
            _sheet = sheet;
            _excel = new ExcelTestData(_excelPath, sheet, tc);
            _searchText = _excel.GetValue("Search Text");
            _searchText.Should().NotBeNullOrWhiteSpace();
        }

        [When(@"I search on Google with that text")]
        public async Task WhenISearch()
        {
            var browser = PlaywrightFixture.Browser;

            _context = await browser.NewContextAsync();
            _page = await _context.NewPageAsync();

            await _page.GotoAsync("https://www.google.com/");
            await _page.FillAsync("textarea[name='q']", _searchText);
            await _page.PressAsync("textarea[name='q']", "Enter");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        [Then(@"the search box should contain that text")]
        public async Task ThenBoxShouldContain()
        {
            var value = await _page.InputValueAsync("textarea[name='q']");
            value.Should().Be(_searchText);
            await _context.CloseAsync();
        }

        [Given(@"I get a string from database")]
        public async Task GivenIGetAStringFromDatabase()
        {
            await using var conn = new NpgsqlConnection(_db.ConnectionString);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand("SELECT test_string FROM google_search LIMIT 1", conn);
            var result = await cmd.ExecuteScalarAsync();
            _searchText = result.ToString();
        }

        [When(@"I search on Google")]
        public async Task WhenISearchOnGoogle()
        {
            var browser = PlaywrightFixture.Browser;

            _context = await browser.NewContextAsync();
            _page = await _context.NewPageAsync();

            await _page.GotoAsync("https://www.saucedemo.com/v1/");
            await _page.FillAsync("//input[@id='user-name']", _searchText);
            await _page.WaitForTimeoutAsync(5000);
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        [Then(@"the search box should contain that string")]
        public async Task ThenTheSearchBoxShouldContainThatString()
        {
            var value = await _page.InputValueAsync("//input[@id='user-name']");
            value.Should().Be(_searchText);
            await _context.CloseAsync();
        }
    }
}
