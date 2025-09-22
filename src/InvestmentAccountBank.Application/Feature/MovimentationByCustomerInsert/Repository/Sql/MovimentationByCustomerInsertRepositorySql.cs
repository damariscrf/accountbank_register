using System;

namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Repository.Sql
{
    public static class MovimentationByCustomerInsertRepositorySql
    {
        internal const string _queryInsert = @"INSERT INTO 
                                             public.""TB_CLIENTE_MOVIMENTACAO""( ""CLIENTE_ID"", ""CLIENTE_CONTA_ID"", ""TIPO_DE_LANCAMENTO"", ""DAT_MOVIMENTACAO"", ""VL_LANCAMENTO"")
                                             VALUES(@CustomerTradingAccount,@CustomerBankAccount,@MovimentationDescription,@MovimentationDate,@MovimentationValue)";
    }
}
