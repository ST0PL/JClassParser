namespace JClassParser.JSpec.ClassFile.Readers
{

    internal static class CodeAttributeReader
    {
        public static CodeAttribute Read(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort maxStack = Utils.ReadU2(data, ref offset);
            ushort maxLocals = Utils.ReadU2(data, ref offset);
            uint codeLength = Utils.ReadU4(data, ref offset);

            byte[] code = data[offset..(offset+(int)codeLength)].ToArray();
            offset += (int)codeLength;

            ushort exceptionTableLength = Utils.ReadU2(data, ref offset);
            var exceptionTable = new ExceptionHandlerEntry[exceptionTableLength];
            for (int i = 0; i < exceptionTableLength; i++)
            {
                ushort startPc = Utils.ReadU2(data, ref offset);
                ushort endPc = Utils.ReadU2(data, ref offset);
                ushort handlerPc = Utils.ReadU2(data, ref offset);
                string? catchType = Utils.ResolveClassNameOrNull(constantPool, Utils.ReadU2(data, ref offset));
                exceptionTable[i] = new ExceptionHandlerEntry(startPc, endPc, handlerPc, catchType);
            }

            var attributes = AttributeReader.Read(constantPool, data, ref offset);
            return new CodeAttribute(maxStack, maxLocals, code, exceptionTable, attributes);
        }

        public static StackMapTableAttribute ReadStackMapTable(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var entries = new StackMapFrame[count];

            for (int i = 0; i < count; i++)
            {
                byte frameType = Utils.ReadU1(data, ref offset);
                entries[i] = frameType switch
                {
                    <= 63 => new SameFrame(frameType),
                    <= 127 => new SameLocals1StackItemFrame(frameType, ReadVerificationType(constantPool, data, ref offset)),
                    247 => new SameLocals1StackItemFrameExtended(Utils.ReadU2(data, ref offset), ReadVerificationType(constantPool, data, ref offset)),
                    >= 248 and <= 250 => new ChopFrame(frameType, Utils.ReadU2(data, ref offset)),
                    251 => new SameFrameExtended(Utils.ReadU2(data, ref offset)),
                    >= 252 and <= 254 => new AppendFrame(frameType, Utils.ReadU2(data, ref offset), ReadVerificationTypes(constantPool, data, ref offset, frameType - 251)),
                    255 => ReadFullFrame(constantPool, data, ref offset),
                    _ => throw new InvalidDataException($"Reserved stack_map_frame tag: {frameType}")
                };
            }

            return new StackMapTableAttribute(entries);
        }

        private static FullFrame ReadFullFrame(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort offsetDelta = Utils.ReadU2(data, ref offset);
            ushort localsCount = Utils.ReadU2(data, ref offset);
            var locals = ReadVerificationTypes(constantPool, data, ref offset, localsCount);
            ushort stackCount = Utils.ReadU2(data, ref offset);
            var stack = ReadVerificationTypes(constantPool, data, ref offset, stackCount);
            return new FullFrame(offsetDelta, locals, stack);
        }

        private static VerificationTypeInfo[] ReadVerificationTypes(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset, int count)
        {
            var result = new VerificationTypeInfo[count];
            for (int i = 0; i < count; i++)
                result[i] = ReadVerificationType(constantPool, data, ref offset);
            return result;
        }

        private static VerificationTypeInfo ReadVerificationType(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            byte tag = Utils.ReadU1(data, ref offset);
            return tag switch
            {
                0 => new TopVariableInfo(),
                1 => new IntegerVariableInfo(),
                2 => new FloatVariableInfo(),
                3 => new DoubleVariableInfo(),
                4 => new LongVariableInfo(),
                5 => new NullVariableInfo(),
                6 => new UninitializedThisVariableInfo(),
                7 => new ObjectVariableInfo(Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset))),
                8 => new UninitializedVariableInfo(Utils.ReadU2(data, ref offset)),
                _ => throw new InvalidDataException($"Unknown verification_type_info tag: {tag}")
            };
        }
    }
}
