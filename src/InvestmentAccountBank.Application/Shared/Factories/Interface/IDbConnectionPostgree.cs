using System.Data;

namespace InvestmentAccountBank.Application.Shared.Factories.Interface
{
    public interface IDbConnectionPostgree
    {
        IDbConnection GetConnectionStringPostgree();
    }
}
