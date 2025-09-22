namespace InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Repository.Sql
{
    public static class MovimentationByCustomerGetRepositorySql
    {
        internal const string _query = @"SELECT
                                            ""TB_CLIENTE"".""CLIENTE_ID"" AS CustomerTradingAccount,
                                            ""TB_CLIENTE"".""NOME"" AS Name,
                                            ""TB_CLIENTE"".""CPF"" AS Document,
                                            ""TB_CLIENTE_MOVIMENTACAO"".""CLIENTE_CONTA_ID"" AS CustomerBankAccount,
                                            ""TB_CLIENTE_MOVIMENTACAO"".""VL_LANCAMENTO"" AS MovimentationValue,
                                            ""TB_CLIENTE_MOVIMENTACAO"".""TIPO_DE_LANCAMENTO"" AS MovimentationDescription,
                                            ""TB_CLIENTE_MOVIMENTACAO"".""DAT_MOVIMENTACAO"" AS MovimentationDate
                                         FROM
                                            ""TB_CLIENTE"" 
                                         INNER JOIN 
                                            ""TB_CLIENTE_MOVIMENTACAO"" ON ""TB_CLIENTE_MOVIMENTACAO"".""CLIENTE_ID"" = ""TB_CLIENTE"".""CLIENTE_ID""
                                         WHERE 
                                            ""TB_CLIENTE"".""CLIENTE_ID"" = @CustomerTradingAccount";
    }
}
