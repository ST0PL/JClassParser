namespace JClassParser.JSpec.ClassFile.Readers
{
    internal class FieldsReader
    {
        public static FieldInfo[] Read(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            var length = Utils.ReadU2(data, ref offset);

            var fields = new FieldInfo[length];

            for(int i = 0; i < length; i++)
            {
                fields[i] = new(
                    (FieldAccessFlags)Utils.ReadU2(data, ref offset),
                    Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!,
                    Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!,
                    AttributeReader.Read(constantPool, data, ref offset));
            }

            return fields;
        }
    }
}
