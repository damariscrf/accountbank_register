using Dapper;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Interface;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models;
using InvestmentAccountBank.Application.Shared.Configuration;
using InvestmentAccountBank.Application.Shared.Factories.Interface;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Repository.Sql.MovimentationByCustomerGetRepositorySql;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Repository
{
    public class MovimentationByCustomerGetRepository(IDbConnectionPostgree connection,
        IOptions<TimeoutOptions> options) : IMovimentationByCustomerGetRepository
    {
        public async Task<IEnumerable<MovimentationByCustomerGetOuput>> MovimentationByCustomerGetAsync(int customerTradingAccount, CancellationToken cancellationToken)
        {
            var lookup = new Dictionary<int, MovimentationByCustomerGetOuput>();
            using var conn = connection.GetConnectionStringPostgree();

            await conn.QueryAsync<MovimentationByCustomerGetOuput, Movimentation, MovimentationByCustomerGetOuput>(new CommandDefinition(
               parameters: new
               {
                   CustomerTradingAccount = customerTradingAccount
               },
               cancellationToken: cancellationToken,
               commandText: _query,
               commandTimeout: options.Value.TimeoutDefault10seconds
               ),
               (row, movimentationCustomer) =>
               {
                   if (!lookup.TryGetValue(row.CustomerTradingAccount, out var resultRow))
                   {
                       resultRow = row;
                       lookup.Add(row.CustomerTradingAccount, resultRow);
                   }
                   resultRow.Movimentations ??= [];
                   if (movimentationCustomer != null)
                   {
                       resultRow.Movimentations.Add(movimentationCustomer);
                   }
                   return resultRow;
               }, splitOn: "CustomerBankAccount"
            );
            return lookup.Values;
        }
    }
}
