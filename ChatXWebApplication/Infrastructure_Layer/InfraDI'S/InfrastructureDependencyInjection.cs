using Core_Layer.InterfaceRepositories;
using Core_Layer.InterfaceRepositories.UnitOfWorkInterface;
using Core_Layer.InterfaceSecurity;
using Infrastructure_Layer.Persistence.ImplementationRepo;
using Infrastructure_Layer.Persistence.ImplementationRepo.Security;
using Infrastructure_Layer.Persistence.ImplementationRepo.UnitOfWorkImplementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure_Layer.Data.InfraDI_S
{
    public static class InfrastructureDependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration) => services
            .AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("ChatXConnection")))
            .AddScoped<IPasswordService, PasswordService>()
            .AddScoped<IConversationRepo, ConversationRepo>()
            .AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped<IUserRepo, UserRepo>()
            .AddScoped<IMessageRepo, MessageRepo>()
            .AddScoped<IConversationMemberRepo, ConversationMemberRepo>();
    }
}
