namespace JClassParser.JSpec.ClassFile.Readers
{
    internal static class InterfacesReader
    {
        public static string[] Read(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            var length = Utils.ReadU2(data, ref offset);
            var interfaces = new string[length];

            for(int i = 0; i< length; i++)
                interfaces[i] = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset))!;

            return interfaces;
        }
    }
}
