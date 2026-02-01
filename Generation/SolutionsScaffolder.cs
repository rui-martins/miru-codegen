using System.Diagnostics;
using MiruCodeGen.Helpers;
using MiruCodeGen.Models;

namespace MiruCodeGen.Generation
{
    public static class SolutionsScaffolder
    {
        public static void Create(GenerationContext ctx)
        {
            Directory.CreateDirectory(ctx.RootDir);
            Directory.CreateDirectory(ctx.SrcDir);

            CreateSolution(ctx);

            CreateApiProject(ctx);
            CreateBusinessProject(ctx);
            CreateCoreProject(ctx);

            AddProjectsToSolution(ctx);
            AddProjectReferences(ctx);
        }

        private static void CreateSolution(GenerationContext ctx)
        {
            Run("dotnet", $"new sln -n {ctx.SolutionName}", ctx.RootDir);
        }

        private static void CreateApiProject(GenerationContext ctx)
        {
            Run("dotnet",
                $"new webapi -n {ctx.ApiProjectName} --framework {ctx.Project.TargetFramework} --use-controllers --no-https",
                ctx.SrcDir);

            CleanApiProject(ctx);
            ModifyProgramCs(ctx);
        }

        private static void CreateBusinessProject(GenerationContext ctx)
        {
            Run("dotnet",
                $"new classlib -n {ctx.BusinessProjectName} --framework {ctx.Project.TargetFramework}",
                ctx.SrcDir);

            CleanBusinessProject(Path.Combine(ctx.SrcDir, ctx.BusinessProjectName));
        }

        private static void CreateCoreProject(GenerationContext ctx)
        {
            var coreDir = PathResolver.CoreProject(ctx);
            Directory.CreateDirectory(coreDir);

            // Copy template files with namespace replacement
            CopyTemplateFile(
                Path.Combine(PathResolver.CoreTemplates, "IWebApiManager.cs"),
                Path.Combine(coreDir, "IWebApiManager.cs"),
                ctx);

            CopyTemplateFile(
                Path.Combine(PathResolver.CoreTemplates, "WebApiManager.cs"),
                Path.Combine(coreDir, "WebApiManager.cs"),
                ctx);

            // Create .csproj from template
            var csprojTemplatePath = Path.Combine(PathResolver.CoreTemplates, "CoreProject.csproj.template");
            var csprojPath = Path.Combine(coreDir, $"{ctx.CoreProjectName}.csproj");
            CopyTemplateFile(csprojTemplatePath, csprojPath, ctx);
        }

        private static void ModifyProgramCs(GenerationContext ctx)
        {
            var apiDir = PathResolver.ApiProject(ctx);
            var programPath = Path.Combine(apiDir, "Program.cs");

            var content = $@"using {ctx.ApiProjectName};

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Startup.ConfigureServices(builder.Services);

var app = builder.Build();

Startup.ConfigureApp(app);

app.Run();
";
            File.WriteAllText(programPath, content);
        }

        private static void CopyTemplateFile(string sourcePath, string destPath, GenerationContext ctx)
        {
            var content = File.ReadAllText(sourcePath);

            // Replace template placeholders
            content = content.Replace("{{Namespace}}", ctx.CoreProjectName);
            content = content.Replace("{{TargetFramework}}", ctx.Project.TargetFramework);

            File.WriteAllText(destPath, content);
        }

        private static void AddProjectsToSolution(GenerationContext ctx)
        {
            Run("dotnet",
                $"sln add src/{ctx.ApiProjectName}/{ctx.ApiProjectName}.csproj",
                ctx.RootDir);

            Run("dotnet",
                $"sln add src/{ctx.BusinessProjectName}/{ctx.BusinessProjectName}.csproj",
                ctx.RootDir);

            Run("dotnet",
                $"sln add src/{ctx.CoreProjectName}/{ctx.CoreProjectName}.csproj",
                ctx.RootDir);
        }

        private static void AddProjectReferences(GenerationContext ctx)
        {
            // Api references Business and Core
            Run("dotnet",
                $"add src/{ctx.ApiProjectName}/{ctx.ApiProjectName}.csproj reference " +
                $"src/{ctx.BusinessProjectName}/{ctx.BusinessProjectName}.csproj",
                ctx.RootDir);

            Run("dotnet",
                $"add src/{ctx.ApiProjectName}/{ctx.ApiProjectName}.csproj reference " +
                $"src/{ctx.CoreProjectName}/{ctx.CoreProjectName}.csproj",
                ctx.RootDir);

            // Business references Core
            Run("dotnet",
                $"add src/{ctx.BusinessProjectName}/{ctx.BusinessProjectName}.csproj reference " +
                $"src/{ctx.CoreProjectName}/{ctx.CoreProjectName}.csproj",
                ctx.RootDir);
        }

        private static void CleanApiProject(GenerationContext ctx)
        {
            var apiProjectDir = Path.Combine(ctx.SrcDir, ctx.ApiProjectName);
            DeleteIfExists(Path.Combine(apiProjectDir, "WeatherForecast.cs"));
            DeleteIfExists(Path.Combine(apiProjectDir, "Controllers", "WeatherForecastController.cs"));
            DeleteIfExists(Path.Combine(apiProjectDir, $"{ctx.ApiProjectName}.http"));
        }

        private static void CleanBusinessProject(string businessProjectDir)
        {
            DeleteIfExists(Path.Combine(businessProjectDir, "Class1.cs"));
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }

        private static void Run(string file, string args, string workingDir)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = file,
                    Arguments = args,
                    WorkingDirectory = workingDir,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                }
            };

            process.Start();
            process.WaitForExit();
        }
    }
}
