namespace JClassParser.JSpec.ClassFile
{
    // 4.7.4. verification_type_info union
    public readonly record struct TopVariableInfo;
    public readonly record struct IntegerVariableInfo;
    public readonly record struct FloatVariableInfo;
    public readonly record struct DoubleVariableInfo;
    public readonly record struct LongVariableInfo;
    public readonly record struct NullVariableInfo;
    public readonly record struct UninitializedThisVariableInfo;
    public readonly record struct ObjectVariableInfo(string ClassName);
    public readonly record struct UninitializedVariableInfo(ushort Offset);

    public union VerificationTypeInfo(
        TopVariableInfo,
        IntegerVariableInfo,
        FloatVariableInfo,
        DoubleVariableInfo,
        LongVariableInfo,
        NullVariableInfo,
        UninitializedThisVariableInfo,
        ObjectVariableInfo,
        UninitializedVariableInfo
    );

    // 4.7.4. stack_map_frame union
    public sealed record SameFrame(byte FrameType); // 0..63
    public sealed record SameLocals1StackItemFrame(byte FrameType, VerificationTypeInfo StackItem); // 64..127
    public sealed record SameLocals1StackItemFrameExtended(ushort OffsetDelta, VerificationTypeInfo StackItem); // 247
    public sealed record ChopFrame(byte FrameType, ushort OffsetDelta); // 248..250
    public sealed record SameFrameExtended(ushort OffsetDelta); // 251
    public sealed record AppendFrame(byte FrameType, ushort OffsetDelta, VerificationTypeInfo[] Locals); // 252..254
    public sealed record FullFrame(ushort OffsetDelta, VerificationTypeInfo[] Locals, VerificationTypeInfo[] Stack); // 255

    public union StackMapFrame(
        SameFrame,
        SameLocals1StackItemFrame,
        SameLocals1StackItemFrameExtended,
        ChopFrame,
        SameFrameExtended,
        AppendFrame,
        FullFrame
    );
}
