using Autofac;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Interface;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Repository;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Interface;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Repository;
using InvestmentAccountBank.Application.Shared.Configuration;
using InvestmentAccountBank.Application.Shared.Factories;
using InvestmentAccountBank.Application.Shared.Factories.Interface;
using Microsoft.Extensions.Options;

namespace InvestmentAccountBank.Application.Shared.AutofacModules
{
    public class ModuleRepository : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<DbConnectionPostgree>().As<IDbConnectionPostgree>().SingleInstance();

            builder.Register(container =>
            {
                var connectionPostgree = container.Resolve<IDbConnectionPostgree>();
                var options = container.Resolve<IOptions<TimeoutOptions>>();

                return new MovimentationByCustomerGetRepository(connectionPostgree,options);
            }).As<IMovimentationByCustomerGetRepository>();
           
            builder.Register(container =>
            {
                var connectionPostgree = container.Resolve<IDbConnectionPostgree>();
                var options = container.Resolve<IOptions<TimeoutOptions>>();

                return new MovimentationByCustomerInsertRepository(connectionPostgree, options);
            }).As<IMovimentationByCustomerInsertRepository>();
        }
    }
}
