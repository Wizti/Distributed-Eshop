using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Filters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLib.Middlewares.Config
{
    public static class LogConfig
    {
        public static Logger GetConfig(string filePrefix)
        {
            var path = $"Logs/{filePrefix}-log-.json";
            var logger =  new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .MinimumLevel.Override("System", LogEventLevel.Information)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Filter.ByExcluding(Matching.WithProperty<string>("RequestPath", p =>
                    p.StartsWith("/swagger") || p.StartsWith("/_framework") || p.StartsWith("/_vs")))
                .WriteTo.File
                (
                    path,
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] (GatewayReq:{GatewayRequestId} ServiceReq:{RequestId} Sess:{SessionId} User:{UserId}) {Message:lj}{NewLine}{Exception}"
                )
                .WriteTo.Console
                (
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] (GatewayReq:{GatewayRequestId} ServiceReq:{RequestId} Sess:{SessionId} User:{UserId}) {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();
            return logger;

        }
    }
}
