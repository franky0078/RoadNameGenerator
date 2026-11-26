using Colossal.Serialization.Entities;
using Unity.Entities;

namespace RoadNameGenerator.Systems
{
    // Attach the override to the district itself so it is saved with the city.
    public struct DistrictNamingStyle : IComponentData, ISerializable
    {
        public int Style;

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(Style);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out Style);
        }
    }
}
