namespace JClassParser.JSpec.ClassFile.Readers
{
    public class ClassReader
    {
        public static ClassFile Read(ReadOnlySpan<byte> data)
        {
            int offset = 0;

            var magic = Utils.ReadU4(data, ref offset);
            var minorVersion = Utils.ReadU2(data, ref offset);
            var majorVersion = Utils.ReadU2(data, ref offset);
            var constantPool = ConstantPoolReader.Read(data, ref offset);

            return new(
                magic,
                minorVersion,
                majorVersion,
                constantPool,
                (ClassAccessFlags)Utils.ReadU2(data, ref offset),
                Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset)),
                Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset)),
                InterfacesReader.Read(constantPool, data, ref offset),
                FieldsReader.Read(constantPool, data, ref offset),
                MethodsReader.Read(constantPool, data, ref offset),
                AttributeReader.Read(constantPool, data, ref offset));
        }
    }
}
