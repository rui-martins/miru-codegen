using MiruCodeGen.Models;
using MiruCodeGen.Models.Entity;

namespace MiruCodeGen.Generation
{
    public static class CodeGenerationPipeline
    {
        public static void Run(GenerationContext ctx)
        {
            GenerateBusinessLayer(ctx);
            GenerateApiLayer(ctx);
            GenerateStartup(ctx);
        }

        private static void GenerateApiLayer(GenerationContext ctx)
        {
            foreach (EntityModel entity in ctx.Entities)
            {
                ControllerGenerator.Generate(ctx, entity);
            }
        }

        private static void GenerateBusinessLayer(GenerationContext ctx)
        {
            foreach (EntityModel entity in ctx.Entities)
            {
                BusinessEntitiesGenerator.Generate(ctx, entity);
                ManagerGenerator.Generate(ctx, entity);
            }
        }

        private static void GenerateStartup(GenerationContext ctx)
        {
            StartupGenerator.Generate(ctx);
        }
    }
}
