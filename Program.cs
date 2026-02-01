using MiruCodeGen.Core;
using MiruCodeGen.Models;
using MiruCodeGen.Generation;
using MiruCodeGen.Helpers;

namespace MiruCodeGen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return;
            }

            var command = args[0].ToLowerInvariant();
            var argument = args.Length > 1 ? args[1] : null;

            switch (command)
            {
                case "create":
                    HandleCreate(args);
                    break;

                case "regen":
                    // future
                    break;

                case "clean":
                    // future
                    break;

                default:
                    PrintHelp($"❌ Unknown command '{command}'");
                    break;
            }
        }

        private static void HandleCreate(string[] args)
        {
            if (args.Length < 3)
            {
                PrintHelp("❌ Usage: miru create <AppName> <OutputPath>");
                return;
            }

            var appName = args[1];
            var outputArg = args[2];

            var outputDir = ResolveOutputDir(outputArg);

            Console.WriteLine($"📦 App Name : {appName}");
            Console.WriteLine($"📂 Output   : {outputDir}");

            // Load project config (relative to where the generator lives for now)
            var projectConfig = YamlLoader.Load<ProjectConfig>("project.miru.yaml");

            projectConfig.Project.Name = appName;
            var context = new GenerationContext
            {
                Project = projectConfig.Project,
                Layers = projectConfig.Layers,
                Includes = projectConfig.Includes,
                RootDir = outputDir,
                WorkingDir = Directory.GetCurrentDirectory()
            };

            SolutionBuilder.Create(context);
        }

        private static string ResolveOutputDir(string outputArg)
        {
            var cwd = Directory.GetCurrentDirectory();

            return Path.IsPathRooted(outputArg)
                ? Path.GetFullPath(outputArg)
                : Path.GetFullPath(Path.Combine(cwd, outputArg));
        }

        private static void PrintHelp(string? errorMessage = null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(errorMessage ?? "❌ Invalid arguments.");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  dotnet run create <AppName>   # Create a new solution");
            Console.WriteLine("  dotnet run regen [Target]     # Regenerate code (default: all)");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("  dotnet run create MyApp");
            Console.WriteLine("  dotnet run regen Entities");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
