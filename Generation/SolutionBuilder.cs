using MiruCodeGen.Core;
using MiruCodeGen.Models;
using MiruCodeGen.Models.Entity;

namespace MiruCodeGen.Generation
{
    public static class SolutionBuilder
    {
        public static void Create(GenerationContext ctx)
        {
            Console.WriteLine($"🧠 Loading configs...");
            Console.WriteLine($"✅ Creating project '{ctx.Project.Name}' targeting {ctx.Project.TargetFramework}");
            Console.WriteLine($"📂 Output: {ctx.RootDir}");
            Console.WriteLine();

            LoadEntities(ctx);

            SolutionsScaffolder.Create(ctx);
            CodeGenerationPipeline.Run(ctx);
        }

        private static void LoadEntities(GenerationContext ctx)
        {
            foreach (var pattern in ctx.Includes)
            {
                var files = Directory.GetFiles(
                    ctx.WorkingDir,
                    pattern,
                    SearchOption.AllDirectories);

                foreach (var file in files)
                {
                    Console.WriteLine($"📄 Loading entity file: {file}");

                    var yaml = YamlLoader.Load<EntityModelYaml>(file);

                    foreach (var entity in yaml.Entities)
                    {
                        ctx.Entities.Add(entity);
                    }
                }
            }
        }
    }
}
