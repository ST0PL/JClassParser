namespace JClassParser.JSpec.ClassFile.Readers
{
    internal static class MethodsReader
    {
        public static MethodInfo[] Read(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            var length = Utils.ReadU2(data, ref offset);

            var methods = new MethodInfo[length];

            for (int i = 0; i < length; i++)
            {
                methods[i] = new(
                    (MethodAccessFlags)Utils.ReadU2(data, ref offset),
                    Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!,
                    Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!,
                    AttributeReader.Read(constantPool, data, ref offset));
            }

            return methods;
        }
    }
}
