using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Models;
using System.Threading;
using System.Threading.Tasks;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Interface
{
    public interface IMovimentationByCustomerInsertRepository
    {
        Task<bool> MovimentationByCustomerInsertAsync(MovimentationByCustomerInsertInput request, CancellationToken cancellationToken);
    }
}
