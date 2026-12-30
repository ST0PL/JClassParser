namespace JClassParser.JSpec.ClassFile
{
    public enum ConstantPoolTags : byte
    {
        CONSTANT_Utf8 = 1,
        CONSTANT_Integer = 3,
        CONSTANT_Float = 4,
        CONSTANT_Long = 5,
        CONSTANT_Double = 6,
        CONSTANT_Class = 7,
        CONSTANT_String = 8,
        CONSTANT_Fieldref = 9,
        CONSTANT_Methodref = 10,
        CONSTANT_InterfaceMethodref = 11,
        CONSTANT_NameAndType = 12,
        CONSTANT_MethodHandle = 15,
        CONSTANT_MethodType = 16,
        CONSTANT_Dynamic = 17,
        CONSTANT_InvokeDynamic = 18,
        CONSTANT_Module = 19,
        CONSTANT_Package = 20
    }

    public enum ReferenceKind : byte
    {
        REF_getField = 1,
        REF_getStatic = 2,
        REF_putField = 3,
        REF_putStatic = 4,
        REF_invokeVirtual = 5,
        REF_invokeStatic = 6,
        REF_invokeSpecial = 7,
        REF_newInvokeSpecial = 8,
        REF_invokeInterface = 9
    }

    public abstract record ConstantPoolInfo(ConstantPoolTags Tag);

    public sealed record ConstantClassInfo(ushort NameIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Class);

    public abstract record ConstantMemberRefInfo(ConstantPoolTags Tag, ushort ClassIndex, ushort NameAndTypeIndex)
        : ConstantPoolInfo(Tag);

    public sealed record ConstantFieldrefInfo(ushort ClassIndex, ushort NameAndTypeIndex)
        : ConstantMemberRefInfo(ConstantPoolTags.CONSTANT_Fieldref, ClassIndex, NameAndTypeIndex);

    public sealed record ConstantMethodrefInfo(ushort ClassIndex, ushort NameAndTypeIndex)
        : ConstantMemberRefInfo(ConstantPoolTags.CONSTANT_Methodref, ClassIndex, NameAndTypeIndex);

    public sealed record ConstantInterfaceMethodrefInfo(ushort ClassIndex, ushort NameAndTypeIndex)
        : ConstantMemberRefInfo(ConstantPoolTags.CONSTANT_InterfaceMethodref, ClassIndex, NameAndTypeIndex);

    public sealed record ConstantStringInfo(ushort StringIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_String);

    public sealed record ConstantIntegerInfo(int Value)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Integer);

    public sealed record ConstantFloatInfo(float Value)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Float);

    public sealed record ConstantLongInfo(long Value)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Long);

    public sealed record ConstantDoubleInfo(double Value)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Double);

    public sealed record ConstantNameAndTypeInfo(ushort NameIndex, ushort DescriptorIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_NameAndType);

    public sealed record ConstantUtf8Info(string Value)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Utf8);

    public sealed record ConstantMethodHandleInfo(ReferenceKind ReferenceKind, ushort ReferenceIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_MethodHandle);

    public sealed record ConstantMethodTypeInfo(ushort DescriptorIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_MethodType);

    public sealed record ConstantDynamicInfo(ushort BootstrapMethodAttrIndex, ushort NameAndTypeIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Dynamic);

    public sealed record ConstantInvokeDynamicInfo(ushort BootstrapMethodAttrIndex, ushort NameAndTypeIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_InvokeDynamic);

    public sealed record ConstantModuleInfo(ushort NameIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Module);

    public sealed record ConstantPackageInfo(ushort NameIndex)
        : ConstantPoolInfo(ConstantPoolTags.CONSTANT_Package);
}
