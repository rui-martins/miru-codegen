using MiruCodeGen.Models;

namespace MiruCodeGen.Helpers
{
    public static class PathResolver
    {
        public static string Controllers(GenerationContext ctx) => Path.Combine(ctx.SrcDir, ctx.ApiProjectName, "Controllers");
        public static string BusinessEntities(GenerationContext ctx) => Path.Combine(ctx.SrcDir, ctx.BusinessProjectName, "Entities");
        public static string Managers(GenerationContext ctx) => Path.Combine(ctx.SrcDir, ctx.BusinessProjectName, "Managers");
        public static string CoreProject(GenerationContext ctx) => Path.Combine(ctx.SrcDir, ctx.CoreProjectName);
        public static string CoreTemplates => Path.Combine(AppContext.BaseDirectory, "Templates", "Core");
        public static string ApiProject(GenerationContext ctx) => Path.Combine(ctx.SrcDir, ctx.ApiProjectName);
    }
}
