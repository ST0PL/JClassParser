namespace JClassParser.JSpec.ClassFile
{
    // 4.7.16.1. element_value tags (Table 4.7.16.1-A)
    public enum ElementValueTag : byte
    {
        Byte = (byte)'B',
        Char = (byte)'C',
        Double = (byte)'D',
        Float = (byte)'F',
        Int = (byte)'I',
        Long = (byte)'J',
        Short = (byte)'S',
        Boolean = (byte)'Z',
        String = (byte)'s',
        Enum = (byte)'e',
        Class = (byte)'c',
        Annotation = (byte)'@',
        Array = (byte)'['
    }

    // 4.7.16.1. element_value union
    public sealed record ConstElementValue(ElementValueTag Tag, ConstantValue Value);
    public sealed record EnumConstElementValue(string TypeName, string ConstName);
    public sealed record ClassInfoElementValue(string ClassInfo);
    public sealed record AnnotationElementValue(AnnotationInfo AnnotationValue);
    public sealed record ArrayElementValue(ElementValue[] Values);

    public union ElementValue(
        ConstElementValue,
        EnumConstElementValue,
        ClassInfoElementValue,
        AnnotationElementValue,
        ArrayElementValue
    );

    // 4.7.16. annotation
    public sealed record ElementValuePair(string ElementName, ElementValue Value);
    public sealed record AnnotationInfo(string Type, ElementValuePair[] ElementValuePairs);
    public sealed record ParameterAnnotationInfo(AnnotationInfo[] Annotations);

    // 4.7.20.1. target_info union
    public sealed record TypeParameterTarget(byte TypeParameterIndex);
    public sealed record SupertypeTarget(ushort SupertypeIndex);
    public sealed record TypeParameterBoundTarget(byte TypeParameterIndex, byte BoundIndex);
    public readonly record struct EmptyTarget;
    public sealed record FormalParameterTarget(byte FormalParameterIndex);
    public sealed record ThrowsTarget(ushort ThrowsTypeIndex);
    public sealed record LocalVarTargetEntry(ushort StartPc, ushort Length, ushort Index);
    public sealed record LocalVarTarget(LocalVarTargetEntry[] Table);
    public sealed record CatchTarget(ushort ExceptionTableIndex);
    public sealed record OffsetTarget(ushort Offset);
    public sealed record TypeArgumentTarget(ushort Offset, byte TypeArgumentIndex);

    public union TargetInfo(
        TypeParameterTarget,
        SupertypeTarget,
        TypeParameterBoundTarget,
        EmptyTarget,
        FormalParameterTarget,
        ThrowsTarget,
        LocalVarTarget,
        CatchTarget,
        OffsetTarget,
        TypeArgumentTarget
    );

    public enum TypePathKind : byte
    {
        ArrayType = 0,          // Annotation is deeper in an array type
        NestedType = 1,         // Annotation is deeper in a nested type
        WildcardBound = 2,      // Annotation is on the bound of a wildcard type argument
        TypeArgument = 3        // Annotation is on a type argument of a parameterized type
    }

    // 4.7.20.2. type_path
    public readonly record struct TypePathEntry(TypePathKind TypePathKind, byte TypeArgumentIndex);

    public enum TargetType : byte
    {
        ClassTypeParameter = 0x00,               // class Foo<@A T>
        MethodTypeParameter = 0x01,              // <@A T> void bar()
        Supertype = 0x10,                        // class Foo extends @A Bar
        ClassTypeParameterBound = 0x11,          // class Foo<T extends @A Bar>
        MethodTypeParameterBound = 0x12,         // <T extends @A Bar> void baz()
        Field = 0x13,                            // @A String field;
        MethodReturn = 0x14,                     // @A String bar()
        MethodReceiver = 0x15,                   // void bar(@A Foo this)
        MethodFormalParameter = 0x16,            // void bar(@A String s)
        Throws = 0x17,                           // void bar() throws @A Exception
        LocalVariable = 0x40,                    // @A String s = "hi";
        ResourceVariable = 0x41,                 // try (@A AutoCloseable r = ...)
        ExceptionParameter = 0x42,               // catch (@A Exception e)
        InstanceOf = 0x43,                       // x instanceof @A String
        New = 0x44,                              // new @A Foo()
        ConstructorReference = 0x45,             // @A Foo::new
        MethodReference = 0x46,                  // @A Foo::bar
        Cast = 0x47,                             // (@A String) x
        ConstructorInvocationTypeArgument = 0x48,// new <@A String> Foo()
        MethodInvocationTypeArgument = 0x49,     // obj.<@A String>bar()
        ConstructorReferenceTypeArgument = 0x4A, // Foo::<@A String>new
        MethodReferenceTypeArgument = 0x4B       // Foo::<@A String>bar
    }

    // 4.7.20. type_annotation
    public sealed record TypeAnnotationInfo(
        TargetType TargetType,
        TargetInfo TargetInfo,
        TypePathEntry[] TargetPath,
        string Type,
        ElementValuePair[] ElementValuePairs
    );
}
