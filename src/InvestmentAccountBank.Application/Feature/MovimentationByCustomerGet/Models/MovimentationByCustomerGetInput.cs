using MediatR;
using System.Collections.Generic;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models
{
    public sealed class MovimentationByCustomerGetInput : IRequest<IEnumerable<MovimentationByCustomerGetOuput>>
    {
        public int CustomerTradingAccount { get; set; }

        public MovimentationByCustomerGetInput(int customerTradingAccount)
        {
            CustomerTradingAccount = customerTradingAccount;
        }
    }
}
