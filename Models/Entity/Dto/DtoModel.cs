namespace MiruCodeGen.Models.Entity.Dto
{
    public class DtoModel
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public List<DtoPropertyModel> Properties { get; set; } = new();
    }
}
