

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Session17Api.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Extensions
{
    public class ApplyMigration
    {
        public static async Task ApplyMigrationsAsync(IServiceScope scope)
        {
            var service = scope.ServiceProvider;
            var LoggerFactory = service.GetRequiredService<ILoggerFactory>();

            try
            {
                var dbcontext = service.GetService<EcommerceContext>();
                await dbcontext.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                var logger = LoggerFactory.CreateLogger<ApplyMigration>();
                logger.LogError(ex, "An error occured during apply migration");
            }
        }

    }
}
