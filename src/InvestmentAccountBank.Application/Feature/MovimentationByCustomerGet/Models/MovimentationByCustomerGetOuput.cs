using System;
using System.Collections.Generic;
using System.Linq;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models
{
    public class MovimentationByCustomerGetOuput
    {
        public int CustomerTradingAccount { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
        public decimal Balance => Movimentations != null ? Movimentations.Sum(m => m.MovimentationValue) : 0;
        public IList<Movimentation> Movimentations { get; set; }
    }
    public class Movimentation
    {
        public string CustomerBankAccount { get; set; }
        public string MovimentationDescription { get; set; }
        public DateTime MovimentationDate { get; set; }
        public decimal MovimentationValue { get; set; }
        
    }
}
