using InvestmentAccountBank.Application.Shared.Configuration;
using InvestmentAccountBank.Application.Shared.Factories.Interface;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Data;

namespace InvestmentAccountBank.Application.Shared.Factories
{
    public class DbConnectionPostgree(IOptions<ConnectionStringsOptions> databaseoptions) : IDbConnectionPostgree
    {
        public IDbConnection GetConnectionStringPostgree() =>
            new  NpgsqlConnection(databaseoptions.Value.ConnectionStringPosition);
    }
}
