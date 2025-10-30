using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AuthService.Infrastructure.Oracle
{
    public class OracleConfiguration
    {
        public static void ConfigureOracleDbContext(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("OracleDbConnection");
            services.AddDbContext<AuthDbContext>(options =>
                options.UseOracle(connectionString));
        }
    }
}