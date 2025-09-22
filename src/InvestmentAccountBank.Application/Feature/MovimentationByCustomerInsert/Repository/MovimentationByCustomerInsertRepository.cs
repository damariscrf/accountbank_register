using Dapper;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Interface;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Models;
using InvestmentAccountBank.Application.Shared.Configuration;
using InvestmentAccountBank.Application.Shared.Factories.Interface;
using Microsoft.AspNetCore.JsonPatch.Operations;
using Microsoft.Extensions.Options;
using Npgsql.Replication.PgOutput;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Repository.Sql.MovimentationByCustomerInsertRepositorySql;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Repository
{
    public class MovimentationByCustomerInsertRepository(IDbConnectionPostgree connection,
        IOptions<TimeoutOptions> options) : IMovimentationByCustomerInsertRepository
    {
        public async Task<bool> MovimentationByCustomerInsertAsync(MovimentationByCustomerInsertInput request, CancellationToken cancellationToken)
        {
            
            using var conn = connection.GetConnectionStringPostgree();
            return await conn.ExecuteAsync(new CommandDefinition(
                parameters: new
                {
                    CustomerTradingAccount = request.CustomerTradingAccount,
                    CustomerBankAccount = request.CustomerBankAccount,
                    MovimentationDescription = request.MovimentationDescription,
                    MovimentationDate = request.MovimentationDate,
                    MovimentationValue = request.MovimentationValue
                },
                cancellationToken: cancellationToken,
                commandText: _queryInsert,
                commandTimeout: options.Value.TimeoutDefault10seconds
            )) > 0;
        }
    }
}
