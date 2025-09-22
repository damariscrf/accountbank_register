using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace InvestmentAccountBank.WebApi.Controllers
{
    [ApiController]
    [Produces("application/json")]
    [Route("investmentaccountbank")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
    public class PositionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PositionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{customerTradingAccount}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> MovimentationByCustomerGetAsync(
            [FromRoute] int customerTradingAccount,
            CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(new MovimentationByCustomerGetInput(customerTradingAccount), cancellationToken));
        }

        [HttpPost]
        [Route("{customerTradingAccount}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> MovimentationByCustomerInsertAsync(
            [FromRoute] int customerTradingAccount,
            [FromBody] MovimentationByCustomerInsertInput request,
            CancellationToken cancellationToken)
        {
            request.CustomerTradingAccount = customerTradingAccount;
            await _mediator.Send(request, cancellationToken);
            return Ok();
        }
    }
}
