using Signum.Engine.Maps;
using Signum.Authorization;
using Signum.Translation;
using Signum.Help;
using Signum.Migrations;
using Signum.CodeGeneration;
using Signum.MachineLearning;
using Microsoft.Extensions.Configuration;
using System.IO;
using Southwind.Orders;
using Signum.Dynamic;
using Signum.Engine.Sync;
using Signum.Agent;
using Tensorflow;
using Signum.Utilities.Synchronization;
using System.Text.Json.Serialization;
using System.Text.Json;
using Southwind.Employees;

namespace Southwind.Terminal;

class Program
{
    public static IConfigurationRoot Configuration = null!;

    static int Main(string[] args)
    {
        CRLFChecker.CheckGitCRLF();
        try
        {
            using (AuthLogic.Disable())
            using (CultureInfoUtils.ChangeCulture("en"))
            using (CultureInfoUtils.ChangeCultureUI("en"))
            {
                var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                Configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .AddJsonFile($"appsettings.{env}.json", true)
                    .AddUserSecrets<Program>(optional: true)
                    .AddUserSecretsPerEnvironment<Program>(env, optional: true)
                    .Build();

                DynamicLogic.CodeGenDirectory = @"..\..\..\..\Southwind.Server\CodeGen";
                
                Starter.Start(
                    Configuration.GetConnectionString("ConnectionString")!,
                    Configuration.GetValue<bool>("IsPostgres"), 
                    Configuration.GetConnectionString("AzureStorageConnectionString"),
                    Configuration.GetValue<string>("BroadcastSecret"),
                    Configuration.GetValue<string>("BroadcastUrls"), wsb: null);

                Console.WriteLine("..:: Welcome to Southwind Loading Application ::..");
                SafeConsole.WriteLineColor(env == "live" ? ConsoleColor.Red : env == "test" ? ConsoleColor.Yellow : ConsoleColor.Gray, Connector.Current.ToString());
                Console.WriteLine();

                if (args.Any())
                {
                    switch (args.First().ToLower().Trim('-', '/'))
                    {
                        case "new": Administrator.NewDatabase(); return 0;
                        case "sql": SqlMigrationRunner.SqlMigrations(true); return 0;
                        case "csharp": SouthwindMigrations.CSharpMigrations(true); return 0;
                        case "load": Load(args.Skip(1).ToArray()); return 0;
                        default:
                        {
                            SafeConsole.WriteLineColor(ConsoleColor.Red, "Unkwnown command " + args.First());
                            Console.WriteLine("Examples:");
                            Console.WriteLine("   sql: SQL Migrations");
                            Console.WriteLine("   csharp: C# Migrations");
                            Console.WriteLine("   load 1-4,7: Load processes 1 to 4 and 7");
                            return -1;
                        }
                    }
                } //if(args.Any())

                while (true)
                {
                    Action? action = new ConsoleSwitch<string, Action>
                    {
                        {"N", Administrator.NewDatabase},
                        {"G", CodeGenerator.GenerateCodeConsole },
                        {"SQL", SqlMigrationRunner.SqlMigrations},
                        {"CS", () => SouthwindMigrations.CSharpMigrations(false), "C# Migrations"},
                        {"S", Administrator.Synchronize},
                        {"L", () => Load(null), "Load"},
                        {"CT", TranslationLogic.CopyTranslations},
                    }.Choose();

                    if (action == null)
                        return 0;

                    action();
                }
            }
        }
        catch (Exception e)
        {
            SafeConsole.WriteColor(ConsoleColor.DarkRed, e.GetType().Name + ": ");
            SafeConsole.WriteLineColor(ConsoleColor.Red, e.Message);
            SafeConsole.WriteLineColor(ConsoleColor.DarkRed, e.StackTrace!.Indent(4));
            return -1;
        }
    }

    private static void Load(string[]? args)
    {
        Schema.Current.Initialize();

        OperationLogic.AllowSaveGlobally = true;

        while (true)
        {
            var actions = new ConsoleSwitch<string, Action>
            {
                {"AR", AuthLogic.ImportExportAuthRules},
                {"HL", HelpExportImport.ImportExportHelpMenu},
                {"TP", TrainPredictor},
                {"SO", ShowOrder},
                {"EE", ExportEmbeddings }
            }.ChooseMultipleWithDescription(args);

            if (actions == null)
                return;

            foreach (var acc in actions)
            {
                MigrationLogic.ExecuteLoadProcess(acc.Value, acc.Description);
            }
        }
    }


    static void ExportEmbeddings()
    {
        var lines = Database.Query<EmployeePassageEntity>().Select(a => a.Chunk).ToList().OrderBy().ToArray();
        var embeddings = LanguageModelLogic.DefaultEmbeddingsModel.Value!.RetrieveFromCache()
            .GetEmbeddingsAsync(lines, default)
            .ResultSafe();

        var dic = lines.Zip(embeddings, (l, e) => KeyValuePair.Create(l, e)).ToDictionary();

        File.WriteAllText(@"..\..\..\passagesWithEmbeddings.json", JsonSerializer.Serialize(dic));
    }

    static void ShowOrder()
    {
        var query = Database.Query<OrderEntity>()
          .Where(a => a.Details.Any(l => l.Discount != 0))
          .OrderByDescending(a => a.TotalPrice);

        OrderEntity order = query.First();
    }//ShowOrder

    static void TrainPredictor()
    {
        using (AuthLogic.UnsafeUserSession("Steven"))
        {
            var predictor = Database.Query<PredictorEntity>().SingleEx(a => a.Id == 2);
            predictor.TrainSync();
        }
    }//TrainPredictor
}
