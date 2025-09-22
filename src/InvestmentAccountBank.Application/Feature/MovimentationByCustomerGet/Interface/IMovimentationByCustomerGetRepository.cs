using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Interface
{
    public interface IMovimentationByCustomerGetRepository
    {
        Task<IEnumerable<MovimentationByCustomerGetOuput>> MovimentationByCustomerGetAsync(int customerTradingAccount, CancellationToken cancellationToken);
    }
}
