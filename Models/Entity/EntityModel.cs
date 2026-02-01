using MiruCodeGen.Models.Entity.Controller;
using MiruCodeGen.Models.Entity.Dto;

namespace MiruCodeGen.Models.Entity
{
    public class EntityModel
    {
        public string Name { get; init; } = default!;
        public string Description { get; init; } = default!;
        public string Namespace { get; init; } = default!;
        public string? BaseClass { get; init; }
        public List<DtoModel> Dtos { get; init; } = new();
        public List<ControllerModel> Controllers { get; init; } = new();
    }
}
