namespace JClassParser.JSpec.ClassFile.Readers
{
    internal static class ConstantPoolReader
    {
        public static ConstantPoolInfo[] Read(ReadOnlySpan<byte> data, ref int offset)
        {
            var constantPoolCount = Utils.ReadU2(data, ref offset);
            var infos = new ConstantPoolInfo[constantPoolCount];

            for(int i = 1; i < constantPoolCount; i++)
            {
                var tag = (ConstantPoolTags)Utils.ReadU1(data, ref offset);

                infos[i] = tag switch
                {
                    ConstantPoolTags.CONSTANT_Class => new ConstantClassInfo(Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Fieldref => new ConstantFieldrefInfo(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Methodref => new ConstantMethodrefInfo(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_InterfaceMethodref => new ConstantInterfaceMethodrefInfo(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_String => new ConstantStringInfo(Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Integer => new ConstantIntegerInfo(Utils.ReadInteger(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Float => new ConstantFloatInfo(Utils.ReadFloat(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Long => new ConstantLongInfo(Utils.ReadLong(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Double => new ConstantDoubleInfo(Utils.ReadDouble(data, ref offset)),
                    ConstantPoolTags.CONSTANT_NameAndType => new ConstantNameAndTypeInfo(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_Utf8 => new ConstantUtf8Info(Utils.ReadModifiedUTF8(data, ref offset)),
                    ConstantPoolTags.CONSTANT_MethodHandle => new ConstantMethodHandleInfo((ReferenceKind)Utils.ReadU1(data, ref offset), Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_MethodType => new ConstantMethodTypeInfo(Utils.ReadU2(data, ref offset)),
                    ConstantPoolTags.CONSTANT_InvokeDynamic => new ConstantInvokeDynamicInfo(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset)),
                    _ => throw new InvalidOperationException()
                };

                if (tag is ConstantPoolTags.CONSTANT_Long or ConstantPoolTags.CONSTANT_Double)
                    i++;
            }

            return infos;
        }
    }
}
