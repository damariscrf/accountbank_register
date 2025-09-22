using MediatR;
using System;
using System.Text.Json.Serialization;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Models
{
    public class MovimentationByCustomerInsertInput : IRequest<bool>
    {
        [JsonIgnore]
        public int CustomerTradingAccount { get; set; }
        public string CustomerBankAccount { get; set; }
        public string MovimentationDescription { get; set; }
        public DateTime MovimentationDate { get; set; }
        public decimal MovimentationValue { get; set; }
    }
}