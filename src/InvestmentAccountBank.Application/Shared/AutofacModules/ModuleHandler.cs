using Autofac;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.Models;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerGet.UseCase;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.Models;
using InvestmentAccountBank.Application.Feature.MovimentationByCustomerInsert.UseCase;
using InvestmentAccountBank.Application.Shared.Middlewares;
using MediatR;
using MediatR.Pipeline;
using System.Reflection;

namespace InvestmentAccountBank.Application.Shared.AutofacModules
{
    public class ModuleHandler : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterGeneric(typeof(ExceptionHandler<,>)).As(typeof(IRequestExceptionAction<,>));

            builder.RegisterAssemblyTypes(typeof(MovimentationByCustomerGetInput).GetTypeInfo().Assembly).AsClosedTypesOf(typeof(IRequestHandler<,>));
            builder.RegisterAssemblyTypes(typeof(MovimentationByCustomerGetUseCase).GetTypeInfo().Assembly).AsClosedTypesOf(typeof(IRequestHandler<,>));
            
            builder.RegisterAssemblyTypes(typeof(MovimentationByCustomerInsertInput).GetTypeInfo().Assembly).AsClosedTypesOf(typeof(IRequestHandler<,>));
            builder.RegisterAssemblyTypes(typeof(MovimentationByCustomerInsertUseCase).GetTypeInfo().Assembly).AsClosedTypesOf(typeof(IRequestHandler<,>));
        }
    }
}
