using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace MiruCodeGen.Core
{
    public static class YamlLoader
    {
        public static T Load<T>(string path)
        {
            var yaml = File.ReadAllText(path);

            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();

            return deserializer.Deserialize<T>(yaml);
        }
    }
}
