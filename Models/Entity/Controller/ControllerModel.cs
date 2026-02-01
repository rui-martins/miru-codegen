namespace MiruCodeGen.Models.Entity.Controller
{
    public class ControllerModel
    {
        public string Name { get; set; } = default!;
        public string Route { get; set; } = default!;
        public List<ControllerMethodModel> Methods { get; set; } = new();
    }
}