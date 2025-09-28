using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using System.IO; // Add this using directive

namespace TestProject1.tests.common_test.Config
{


    public static class TestSettingsLoader
    {
        public static TestSettings Load(string? basePath = null)
        {
            basePath ??= Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;

            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath) // This extension method is defined in Microsoft.Extensions.Configuration.FileExtensions
                .AddJsonFile("appsettings.Test.json", optional: true, reloadOnChange: false)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables(prefix: "TEST_") // e.g., TEST_Browser=firefox
                .AddCommandLine(Environment.GetCommandLineArgs()); // for CI params

            // .env (optional)
            var envPath = Path.Combine(basePath, "..", "..", ".env");
            if (File.Exists(envPath))
            {
                foreach (var line in File.ReadAllLines(envPath)
                         .Where(l => !string.IsNullOrWhiteSpace(l) && !l.TrimStart().StartsWith("#")))
                {
                    var kv = line.Split('=', 2);
                    if (kv.Length == 2) Environment.SetEnvironmentVariable(kv[0].Trim(), kv[1].Trim());
                }
                builder.AddEnvironmentVariables(); // reload after .env
            }

            var cfg = builder.Build();
            var settings = new TestSettings();
            cfg.Bind(settings);
            return settings;
        }
    }

}
