using Autofac;
using Microsoft.Extensions.Configuration;

namespace GoalTracker.Infrastructure.DependencyInjection
{
    public class CoreModule : Module
    {
        private readonly IConfiguration _configuration;

        public CoreModule(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void Load(ContainerBuilder builder)
        {
            // Register JwtSettings
            //builder.Register(c =>
            //{
            //    var jwtSettings = new JwtSettings();
            //    _configuration.GetSection("JwtSettings").Bind(jwtSettings);
            //    return jwtSettings;
            //})
            //.AsSelf()
            //.SingleInstance();

            //// Register Services
            //builder.RegisterType<AuthService>()
            //    .As<IAuthService>()
            //    .InstancePerLifetimeScope();

            //builder.RegisterType<GoalService>()
            //    .As<IGoalService>()
            //    .InstancePerLifetimeScope();

            //builder.RegisterType<DailyLogService>()
            //    .As<IDailyLogService>()
            //    .InstancePerLifetimeScope();

            //builder.RegisterType<StreakCalculator>()
            //    .As<IStreakCalculator>()
            //    .InstancePerLifetimeScope();

            //builder.RegisterType<TokenService>()
            //    .As<ITokenService>()
            //    .InstancePerLifetimeScope();
        }
    }
}
