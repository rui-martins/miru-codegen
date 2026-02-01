using MiruCodeGen.Enums;

namespace MiruCodeGen.Models.Entity.Controller
{
    public class ControllerMethodModel
    {
        public string Name { get; set; } = default!;
        public HttpVerb Verb { get; set; }
        public string? Route { get; set; }
        public string? Returns { get; set; }
        public string? Summary { get; set; }
        public List<ControllerParameterModel> Params { get; set; } = new();
    }
}