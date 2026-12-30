namespace JClassParser.JSpec.ClassFile;

public abstract record AttributeInfo(string Name);

// 4.7.1. Unknown
public sealed record UnknownAttributeInfo(string Name, byte[] RawData) : AttributeInfo(Name);

// 4.7.2. ConstantValue
public union ConstantValue(int, long, float, double, string);
public sealed record ConstantValueAttribute(ConstantValue Value) : AttributeInfo("ConstantValue");

// 4.7.3. Code
public sealed record ExceptionHandlerEntry(ushort StartPc, ushort EndPc, ushort HandlerPc, string? CatchType);
public sealed record CodeAttribute(
    ushort MaxStack,
    ushort MaxLocals,
    byte[] Code,
    ExceptionHandlerEntry[] ExceptionTable,
    AttributeInfo[] Attributes
) : AttributeInfo("Code");

// 4.7.4. StackMapTable
public sealed record StackMapTableAttribute(StackMapFrame[] Entries) : AttributeInfo("StackMapTable");

// 4.7.5. Exceptions
public sealed record ExceptionsAttribute(string[] ExceptionTable) : AttributeInfo("Exceptions");

// 4.7.6. Nested class access and property flags (Table 4.7.6-A)
[Flags]
public enum InnerClassAccessFlags : ushort
{
    ACC_PUBLIC = 0x0001,
    ACC_PRIVATE = 0x0002,
    ACC_PROTECTED = 0x0004,
    ACC_STATIC = 0x0008,
    ACC_FINAL = 0x0010,
    ACC_INTERFACE = 0x0200,
    ACC_ABSTRACT = 0x0400,
    ACC_SYNTHETIC = 0x1000,
    ACC_ANNOTATION = 0x2000,
    ACC_ENUM = 0x4000
}

// 4.7.6. InnerClasses
public sealed record InnerClassEntry(
    string InnerClassName,
    string? OuterClassName,
    string? InnerName,
    InnerClassAccessFlags InnerClassAccessFlags
);
public sealed record InnerClassesAttribute(InnerClassEntry[] Classes) : AttributeInfo("InnerClasses");

// 4.7.7. EnclosingMethod
public sealed record EnclosingMethodAttribute(
    string ClassName,
    (string Name, string Descriptor)? Method
) : AttributeInfo("EnclosingMethod");

// 4.7.8. Synthetic
public sealed record SyntheticAttribute() : AttributeInfo("Synthetic");

// 4.7.9. Signature
public sealed record SignatureAttribute(string Signature) : AttributeInfo("Signature");

// 4.7.10. SourceFile
public sealed record SourceFileAttribute(string SourceFile) : AttributeInfo("SourceFile");

// 4.7.11. SourceDebugExtension
public sealed record SourceDebugExtensionAttribute(string DebugExtension) : AttributeInfo("SourceDebugExtension");

// 4.7.12. LineNumberTable
public sealed record LineNumberEntry(ushort StartPc, ushort LineNumber);
public sealed record LineNumberTableAttribute(LineNumberEntry[] LineNumbers) : AttributeInfo("LineNumberTable");

// 4.7.13. LocalVariableTable
public sealed record LocalVariableEntry(
    ushort StartPc,
    ushort Length,
    string Name,
    string Descriptor,
    ushort Index
);
public sealed record LocalVariableTableAttribute(LocalVariableEntry[] LocalVariables) : AttributeInfo("LocalVariableTable");

// 4.7.14. LocalVariableTypeTable
public sealed record LocalVariableTypeEntry(
    ushort StartPc,
    ushort Length,
    string Name,
    string Signature,
    ushort Index
);
public sealed record LocalVariableTypeTableAttribute(LocalVariableTypeEntry[] LocalVariableTypes) : AttributeInfo("LocalVariableTypeTable");

// 4.7.15. Deprecated
public sealed record DeprecatedAttribute() : AttributeInfo("Deprecated");

// 4.7.16. RuntimeVisibleAnnotations
public sealed record RuntimeVisibleAnnotationsAttribute(AnnotationInfo[] Annotations) : AttributeInfo("RuntimeVisibleAnnotations");

// 4.7.17. RuntimeInvisibleAnnotations
public sealed record RuntimeInvisibleAnnotationsAttribute(AnnotationInfo[] Annotations) : AttributeInfo("RuntimeInvisibleAnnotations");

// 4.7.18. RuntimeVisibleParameterAnnotations
public sealed record RuntimeVisibleParameterAnnotationsAttribute(ParameterAnnotationInfo[] ParameterAnnotations) : AttributeInfo("RuntimeVisibleParameterAnnotations");

// 4.7.19. RuntimeInvisibleParameterAnnotations
public sealed record RuntimeInvisibleParameterAnnotationsAttribute(ParameterAnnotationInfo[] ParameterAnnotations) : AttributeInfo("RuntimeInvisibleParameterAnnotations");

// 4.7.20. RuntimeVisibleTypeAnnotations
public sealed record RuntimeVisibleTypeAnnotationsAttribute(TypeAnnotationInfo[] Annotations) : AttributeInfo("RuntimeVisibleTypeAnnotations");

// 4.7.21. RuntimeInvisibleTypeAnnotations
public sealed record RuntimeInvisibleTypeAnnotationsAttribute(TypeAnnotationInfo[] Annotations) : AttributeInfo("RuntimeInvisibleTypeAnnotations");

// 4.7.22. AnnotationDefault
public sealed record AnnotationDefaultAttribute(ElementValue DefaultValue) : AttributeInfo("AnnotationDefault");

// 4.7.23. BootstrapMethods
public sealed record BootstrapMethodEntry(ushort BootstrapMethodRef, ConstantPoolInfo[] BootstrapArguments);
public sealed record BootstrapMethodsAttribute(BootstrapMethodEntry[] BootstrapMethods) : AttributeInfo("BootstrapMethods");

// 4.7.24. MethodParameters access flags
[Flags]
public enum ParameterAccessFlags : ushort
{
    ACC_FINAL = 0x0010,
    ACC_SYNTHETIC = 0x1000,
    ACC_MANDATED = 0x8000
}

// 4.7.24. MethodParameters
public sealed record MethodParameterEntry(string? Name, ParameterAccessFlags AccessFlags);
public sealed record MethodParametersAttribute(MethodParameterEntry[] Parameters) : AttributeInfo("MethodParameters");

// 4.7.25. Module
[Flags]
public enum ModuleFlags : ushort
{
    ACC_OPEN = 0x0020,
    ACC_SYNTHETIC = 0x1000,
    ACC_MANDATED = 0x8000
}

[Flags]
public enum ModuleRequiresFlags : ushort
{
    ACC_TRANSITIVE = 0x0020,
    ACC_STATIC_PHASE = 0x0040,
    ACC_SYNTHETIC = 0x1000,
    ACC_MANDATED = 0x8000
}

[Flags]
public enum ModuleExportsFlags : ushort
{
    ACC_SYNTHETIC = 0x1000,
    ACC_MANDATED = 0x8000
}

[Flags]
public enum ModuleOpensFlags : ushort
{
    ACC_SYNTHETIC = 0x1000,
    ACC_MANDATED = 0x8000
}

public sealed record ModuleRequiresEntry(string ModuleName, ModuleRequiresFlags Flags, string? Version);
public sealed record ModuleExportsEntry(string PackageName, ModuleExportsFlags Flags, string[] ExportsTo);
public sealed record ModuleOpensEntry(string PackageName, ModuleOpensFlags Flags, string[] OpensTo);
public sealed record ModuleProvidesEntry(string ServiceClassName, string[] ProvidesWith);

public sealed record ModuleAttribute(
    string ModuleName,
    ModuleFlags Flags,
    string? Version,
    ModuleRequiresEntry[] Requires,
    ModuleExportsEntry[] Exports,
    ModuleOpensEntry[] Opens,
    string[] Uses,
    ModuleProvidesEntry[] Provides
) : AttributeInfo("Module");

// 4.7.26. ModulePackages
public sealed record ModulePackagesAttribute(string[] Packages) : AttributeInfo("ModulePackages");

// 4.7.27. ModuleMainClass
public sealed record ModuleMainClassAttribute(string MainClass) : AttributeInfo("ModuleMainClass");

// 4.7.28. NestHost
public sealed record NestHostAttribute(string HostClass) : AttributeInfo("NestHost");

// 4.7.29. NestMembers
public sealed record NestMembersAttribute(string[] Classes) : AttributeInfo("NestMembers");

// 4.7.30. Record
public sealed record RecordComponentInfo(
    string Name,
    string Descriptor,
    AttributeInfo[] Attributes
);
public sealed record RecordAttribute(RecordComponentInfo[] Components) : AttributeInfo("Record");

// 4.7.31. PermittedSubclasses
public sealed record PermittedSubclassesAttribute(string[] Classes) : AttributeInfo("PermittedSubclasses");
