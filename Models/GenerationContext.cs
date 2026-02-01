using MiruCodeGen.Models.Entity;
using MiruCodeGen.Models.Entity.Dto;

namespace MiruCodeGen.Models
{
    public class GenerationContext
    {
        public ProjectInfo Project { get; init; } = default!;
        public LayerConfig Layers { get; init; } = default!;

        public List<string> Includes { get; init; } = new();

        public List<DtoModel> Dtos { get; set; } = new();
        public List<EntityModel> Entities { get; set; } = new();

        // Paths (resolved once)
        public string WorkingDir { get; init; } = default!;
        public string RootDir { get; init; } = default!;
        public string SrcDir => Path.Combine(RootDir, "src");

        // Names
        public string SolutionName => Project.Name;
        public string ApiProjectName => $"{Project.Name}.Api";
        public string BusinessProjectName => $"{Project.Name}.Business";
        public string CoreProjectName => $"{Project.Name}.Core";
    }
}
