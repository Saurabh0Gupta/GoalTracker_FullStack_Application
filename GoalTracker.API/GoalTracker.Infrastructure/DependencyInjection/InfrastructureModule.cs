using Autofac;
using AutoMapper;
using GoalTracker.Comman.Mapping;
using GoalTracker.Core.Configuration;
using GoalTracker.Core.Interfaces;
using GoalTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GoalTracker.Infrastructure.DependencyInjection
{
    public class InfrastructureModule : Autofac.Module
    {
        private readonly IConfiguration _configuration;

        public InfrastructureModule(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void Load(ContainerBuilder builder)
        {
            // Register AutoMapper
            builder.Register(context =>
            {
                var config = new MapperConfiguration(cfg =>
                {
                    // Explicitly add assemblies containing AutoMapper profiles
                    cfg.AddMaps(typeof(IAuthService).Assembly); // Core assembly
                    cfg.AddMaps(typeof(InfrastructureModule).Assembly); // Infrastructure assembly
                    cfg.AddMaps(typeof(AuthProfile).Assembly);
                    cfg.AddMaps(typeof(UserProfile).Assembly);
                    cfg.AddMaps(typeof(GoalProfile).Assembly);
                });
                return config;
            }).SingleInstance();

            builder.Register(c => c.Resolve<MapperConfiguration>().CreateMapper())
                .As<IMapper>()
                .InstancePerLifetimeScope();

            // Register DbContext with options
            builder.Register(c =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"));
                return new ApplicationDbContext(optionsBuilder.Options);
            })
            .AsSelf()
            .InstancePerLifetimeScope();

            // Register Repositories from Infrastructure assembly
            builder.RegisterAssemblyTypes(System.Reflection.Assembly.GetExecutingAssembly())
           .Where(t => t.Name.EndsWith("Repository"))
           .AsImplementedInterfaces()
           .InstancePerLifetimeScope();

            // Register UnitOfWork
            builder.RegisterType<GoalTracker.Infrastructure.Repositories.UnitOfWork>()
                .As<IUnitOfWork>()
                .InstancePerLifetimeScope();

            // Register Services from Core assembly
            builder.RegisterAssemblyTypes(typeof(IAuthService).Assembly)
            .Where(t => t.Name.EndsWith("Service"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

            builder.Register(c =>
            {
                var section = _configuration.GetSection("JwtSettings");
                return new JwtSettings
                {
                    SecretKey = section["SecretKey"] ?? string.Empty,
                    Issuer = section["Issuer"] ?? string.Empty,
                    Audience = section["Audience"] ?? string.Empty,
                    AccessTokenExpirationMinutes = int.TryParse(section["AccessTokenExpirationMinutes"], out var accessMin) ? accessMin : 0,
                    RefreshTokenExpirationDays = int.TryParse(section["RefreshTokenExpirationDays"], out var refreshDays) ? refreshDays : 0
                };
            })
            .AsSelf()
            .SingleInstance();  // Singleton since settings don't change
        }
    }
}
