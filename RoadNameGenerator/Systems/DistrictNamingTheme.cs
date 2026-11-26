using Colossal.Serialization.Entities;
using Unity.Entities;

namespace RoadNameGenerator.Systems
{
    // Store the theme separately so existing district country overrides retain their saved format.
    public struct DistrictNamingTheme : IComponentData, ISerializable
    {
        public int Theme;

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(Theme);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out Theme);
        }
    }
}
