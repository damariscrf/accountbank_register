using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Interface;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.UseCase;
public class MovimentationByCustomerGetUseCase(IMovimentationByCustomerGetRepository repository) : IRequestHandler<MovimentationByCustomerGetInput, IEnumerable<MovimentationByCustomerGetOuput>>
{
    public async Task<IEnumerable<MovimentationByCustomerGetOuput>> Handle(MovimentationByCustomerGetInput request, CancellationToken cancellationToken) =>
        await repository.MovimentationByCustomerGetAsync(request.CustomerTradingAccount, cancellationToken);
}
