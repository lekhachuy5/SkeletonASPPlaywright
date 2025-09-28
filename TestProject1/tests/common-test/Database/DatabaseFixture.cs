using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Npgsql;
using Respawn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject1.tests.common_test.Config;
using Xunit;

namespace TestProject1.tests.common_test.Database
{
    public class DatabaseFixture
    {
        private readonly TestSettings _settings;
        private IContainer? _pg;
        private Respawner? _respawner;

        public string ConnectionString { get; private set; } = "";

        public DatabaseFixture(TestSettings settings)
        {
            _settings = settings;
        }

        public async Task StartAsync()
        {


            // Connect db
            ConnectionString = _settings.BuildConnectionString();
            Console.WriteLine(ConnectionString);


            await using var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync();

            _respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
            {
                DbAdapter = DbAdapter.Postgres,
                SchemasToInclude = new[] { "public" }
            });
        }

        public async Task ResetAsync()
        {
            if (_respawner == null) return;

            await using var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync();
            await _respawner.ResetAsync(conn);
        }

        public async Task DisposeAsync()
        {
            if (_pg != null)
                await _pg.DisposeAsync();
        }
    }
}