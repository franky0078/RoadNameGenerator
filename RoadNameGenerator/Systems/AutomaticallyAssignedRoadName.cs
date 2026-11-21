using System;
using Colossal.Serialization.Entities;
using Unity.Collections;
using Unity.Entities;

namespace RoadNameGenerator.Systems
{

    public struct AutomaticallyAssignedRoadName : IComponentData, ISerializable
    {
        public FixedString512Bytes Name;
        public int Style;

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(2);
            writer.Write(Name.ToString());
            writer.Write(Style);
        }

        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out int version);
            if (version < 1 || version > 2)
                throw new InvalidOperationException("Unsupported automatic road name data version.");
            reader.Read(out string name);
            Name = new FixedString512Bytes(name ?? string.Empty);
            Style = -1;
            if (version >= 2)
                reader.Read(out Style);
        }
    }
}
