using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using ModelContextProtocol.Server;
using Signum.API;
using Signum.API.Filters;
using Signum.Authorization;
using Signum.Authorization.AppGrants;
using Signum.Basics;
using Signum.Agent.Skills;
using Signum.Dynamic;
using Signum.Engine.Maps;
using Signum.Mailing;
using Signum.Processes;
using Signum.Rest;
using Signum.Scheduler;
using Signum.Security;
using Signum.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Authentication;
using Signum.Agent;
using Southwind.Globals;

namespace Southwind.Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddUserSecrets(typeof(Program).Assembly);
        builder.Configuration.AddUserSecretsPerEnvironment<Program>(builder.Environment.EnvironmentName, optional: true);
        builder.Services.AddResponseCompression();
        
        builder.Services
            .AddMvc(options => options.AddSignumGlobalFilters())
            //.AddApplicationPart(typeof(SignumServer).Assembly)
            //.AddApplicationPart(typeof(AuthServer).Assembly)
            .AddJsonOptions(options => options.AddSignumJsonConverters());
        builder.Services.AddSignalR();
        builder.Services.AddSignumValidation();

        // Southwind as OAuth authorization server of the Apps (CLI, MCP clients, third-party web apps) acting on behalf of users
        builder.Services.AddAppGrantsAuthorizationServer(builder.Configuration.GetValue<string>("AuthTokenEncryptionKey")!,
            allowHttp: !builder.Environment.EnvironmentName.Equals("production", System.StringComparison.OrdinalIgnoreCase)); //AppGrants

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("HealthCheck", builder =>
            {
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyHeader();
            });
        });

        //https://docs.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-2.1&tabs=visual-studio%2Cvisual-studio-xml
        SwaggerConfig.ConfigureSwaggerService(builder);
        
        builder.Logging.AddProvider(new MCPExceptionLoggerProvider());

       

        builder.Services.AddAgentMcpServer(SouthwindAgentUseCases.MCP); //MCP

        var app = builder.Build();

        app.UseDeveloperExceptionPage();

        app.UseStaticFiles();

        //HeavyProfiler.Enabled = true;
        using (HeavyProfiler.Log("Startup"))
        using (var log = HeavyProfiler.Log("Initial"))
        {
            DynamicLogic.CodeGenDirectory = app.Environment.ContentRootPath + "\\CodeGen";

            Starter.Start(
                app.Configuration.GetConnectionString("ConnectionString")!,
                app.Configuration.GetValue<bool>("IsPostgres"),
                app.Configuration.GetConnectionString("AzureStorageConnectionString"), 
                app.Configuration.GetValue<string>("BroadcastSecret"), 
                app.Configuration.GetValue<string>("BroadcastUrls"), 
                new WebServerBuilder
                {
                    WebApplication = app,
                    AuthTokenEncryptionKey = app.Configuration.GetValue<string>("AuthTokenEncryptionKey")!,
                    MachineName = app.Configuration.GetValue<string?>("ServerName"),
                    DefaultCulture = CultureInfo.GetCultureInfo("en")
                });

            Statics.SessionFactory = new ScopeSessionFactory(new VoidSessionFactory());


            log.Switch("UseEndpoints");

            //Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("../swagger/v1/swagger.json", "Southwind API");
            });//Swagger Configure

            app.UseWhen(req => req.Request.Path.StartsWithSegments("/api/reflection/types"), builder =>
            {
                builder.UseResponseCompression();
            });

           

            app.UseRouting();
            app.UseAuthentication(); // OpenIddict endpoints of AppGrants
            app.UseCors("HealthCheck");

            app.MapControllers();
            app.MapControllerRoute(
                name: "spa-fallback",
                pattern: "{*url}",
                constraints: new { url = new NoAPIContraint() },
                defaults: new { controller = "Home", action = "Index" });

            // The MCP server: OAuth through App Grants (a token issued for /api/mcp only), no API keys
            app.MapAgentMcpServer(SouthwindAgentUseCases.MCP, new AgentMcpServer.Options { Permission = SouthwindPermission.UseMcpServer }); //MCP
        }

        SignumInitializeFilterAttribute.InitializeDatabase = () =>
        {
            using (HeavyProfiler.Log("Startup"))
            using (var log = HeavyProfiler.Log("Initial"))
            {
                log.Switch("Initialize");
                using (AuthLogic.Disable())
                    Schema.Current.Initialize();

                if (app.Configuration.GetValue<bool>("StartBackgroundProcesses"))
                {
                    log.Switch("StartRunningProcesses");
                    ProcessRunner.StartRunningProcessesAfter(5 * 1000);

                    log.Switch("StartScheduledTasks");
                    ScheduleTaskRunner.StartScheduledTaskAfter(5 * 1000);

                    log.Switch("StartRunningEmailSenderAsync");
                    AsyncEmailSender.StartAsyncEmailSenderAfter(5 * 1000);
                }

                SystemEventServer.LogStartStop(app.Lifetime);
                
            }
        };
        app.Run(); 
    }

    class NoAPIContraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            var url = (string?)values[routeKey];

            if (url != null && url.StartsWith("api/"))
                return false;

            return true;
        }
    }
}
