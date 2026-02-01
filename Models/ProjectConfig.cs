namespace MiruCodeGen.Models;

public class ProjectConfig
{
    public ProjectInfo Project { get; set; } = new();
    public LayerConfig Layers { get; set; } = new();
    public List<string> Includes { get; set; } = new();
}

public class ProjectInfo
{
    public string Name { get; set; } = default!;
    public string TargetFramework { get; set; } = "net8.0";
    public string OutputDir { get; set; } = "./output";
}

public class LayerConfig
{
    public bool Api { get; set; }
    public bool Business { get; set; }
    public bool Data { get; set; }
    public bool Integrations { get; set; }
}
