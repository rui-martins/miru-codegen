using MiruCodeGen.Enums;

namespace MiruCodeGen.Models.Entity.Controller
{
    public class ControllerParameterModel
    {
        public string Name { get; set; } = default!;
        public string Type { get; set; } = default!;
        public ParameterSource Source { get; set; }
        public bool IsMandatory { get; set; } = false;
    }
}