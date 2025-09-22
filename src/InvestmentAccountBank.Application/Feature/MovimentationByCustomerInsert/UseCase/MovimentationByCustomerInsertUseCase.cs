using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Interface;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Models;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.UseCase
{
    public class MovimentationByCustomerInsertUseCase : IRequestHandler<MovimentationByCustomerInsertInput, bool>
    {
        private readonly IMovimentationByCustomerInsertRepository _repository;
        private readonly ILogger<MovimentationByCustomerInsertUseCase> _logger;
        public MovimentationByCustomerInsertUseCase(
            IMovimentationByCustomerInsertRepository repository,
            ILogger<MovimentationByCustomerInsertUseCase> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        public async Task<bool> Handle(MovimentationByCustomerInsertInput request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _repository.MovimentationByCustomerInsertAsync(request, cancellationToken);
                if (!result)
                {
                    _logger.LogError("[MovimentationByCustomerInsertUseCase][Handle] Error on update database => CustomerTradingAccount {CustomerTradingAccount}", request.CustomerTradingAccount);
                }
                return result;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[MovimentationByCustomerInsertUseCase][Handle] => Error on update database => CustomerTradingAccount {CustomerTradingAccount}", request.CustomerTradingAccount);
                return false;
            }

        }
    }
}