using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1.tests.common_test.Config
{
    // common-test/Config/TestSettings.cs
    public sealed class TestSettings
    {
        // Playwright
        public string Browser { get; init; } = "chromium";
        public bool Headless { get; init; } = false;
        public int DefaultTimeoutMs { get; init; } = 30000;
        public bool Trace { get; init; } = true;
        public bool RecordVideo { get; init; } = true;

        public string BaseUrl { get; init; } = "https://google.com";

        // DB 
        public string PgHost { get; init; } = "localhost";
        public int PgPort { get; init; } = 5432;
        public string PgUser { get; init; } = "postgres";
        public string PgPassword { get; init; } = "123456";
        public string PgDatabase { get; init; } = "postgres";

        // DB container
        public string? PgImage { get; init; } = null;

        public string BuildConnectionString()
        {
            return $"Host={PgHost};Port={PgPort};Username={PgUser};Password={PgPassword};Database={PgDatabase}";
        }

        public bool Parallel { get; init; } = true;
    }


}
