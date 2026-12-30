namespace JClassParser.JSpec.ClassFile.Readers
{
    internal static class AnnotationReader
    {
        public static AnnotationInfo[] ReadAnnotations(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var result = new AnnotationInfo[count];
            for (int i = 0; i < count; i++)
                result[i] = ReadAnnotation(constantPool, data, ref offset);
            return result;
        }

        public static ParameterAnnotationInfo[] ReadParameterAnnotations(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            byte count = Utils.ReadU1(data, ref offset);
            var result = new ParameterAnnotationInfo[count];
            for (int i = 0; i < count; i++)
                result[i] = new ParameterAnnotationInfo(ReadAnnotations(constantPool, data, ref offset));
            return result;
        }

        public static TypeAnnotationInfo[] ReadTypeAnnotations(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var result = new TypeAnnotationInfo[count];
            for (int i = 0; i < count; i++)
            {
                var targetType = (TargetType)Utils.ReadU1(data, ref offset);
                var targetInfo = ReadTargetInfo(targetType, data, ref offset);
                var targetPath = ReadTypePath(data, ref offset);
                string type = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                var pairs = ReadElementValuePairs(constantPool, data, ref offset);
                result[i] = new TypeAnnotationInfo(targetType, targetInfo, targetPath, type, pairs);
            }
            return result;
        }

        public static ElementValue ReadElementValue(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            var tag = (ElementValueTag)Utils.ReadU1(data, ref offset);
            return tag switch
            {
                ElementValueTag.Byte or ElementValueTag.Char or ElementValueTag.Double or
                ElementValueTag.Float or ElementValueTag.Int or ElementValueTag.Long or
                ElementValueTag.Short or ElementValueTag.Boolean or ElementValueTag.String
                    => new ConstElementValue(tag, Utils.ResolveAnnotationConstantValue(constantPool, Utils.ReadU2(data, ref offset))),

                ElementValueTag.Enum
                    => new EnumConstElementValue(
                        Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!,
                        Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!),

                ElementValueTag.Class
                    => new ClassInfoElementValue(Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!),

                ElementValueTag.Annotation
                    => new AnnotationElementValue(ReadAnnotation(constantPool, data, ref offset)),

                ElementValueTag.Array
                    => new ArrayElementValue(ReadElementValueArray(constantPool, data, ref offset)),

                _ => throw new InvalidDataException($"Unknown element_value tag: {(char)tag}")
            };
        }

        private static AnnotationInfo ReadAnnotation(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            string type = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
            var pairs = ReadElementValuePairs(constantPool, data, ref offset);
            return new AnnotationInfo(type, pairs);
        }

        private static ElementValuePair[] ReadElementValuePairs(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var pairs = new ElementValuePair[count];
            for (int i = 0; i < count; i++)
            {
                string name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                var value = ReadElementValue(constantPool, data, ref offset);
                pairs[i] = new ElementValuePair(name, value);
            }
            return pairs;
        }

        private static ElementValue[] ReadElementValueArray(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var values = new ElementValue[count];
            for (int i = 0; i < count; i++)
                values[i] = ReadElementValue(constantPool, data, ref offset);
            return values;
        }

        private static TargetInfo ReadTargetInfo(TargetType targetType, ReadOnlySpan<byte> data, ref int offset) => targetType switch
        {
            TargetType.ClassTypeParameter or TargetType.MethodTypeParameter
                => new TypeParameterTarget(Utils.ReadU1(data, ref offset)),
            TargetType.Supertype
                => new SupertypeTarget(Utils.ReadU2(data, ref offset)),
            TargetType.ClassTypeParameterBound or TargetType.MethodTypeParameterBound
                => new TypeParameterBoundTarget(Utils.ReadU1(data, ref offset), Utils.ReadU1(data, ref offset)),
            TargetType.Field or TargetType.MethodReturn or TargetType.MethodReceiver
                => new EmptyTarget(),
            TargetType.MethodFormalParameter
                => new FormalParameterTarget(Utils.ReadU1(data, ref offset)),
            TargetType.Throws
                => new ThrowsTarget(Utils.ReadU2(data, ref offset)),
            TargetType.LocalVariable or TargetType.ResourceVariable
                => ReadLocalVarTarget(data, ref offset),
            TargetType.ExceptionParameter => new CatchTarget(Utils.ReadU2(data, ref offset)),
            TargetType.InstanceOf or TargetType.New or TargetType.ConstructorReference or TargetType.MethodReference
            => new OffsetTarget(Utils.ReadU2(data, ref offset)),
            TargetType.Cast or TargetType.ConstructorInvocationTypeArgument or TargetType.MethodInvocationTypeArgument or
            TargetType.ConstructorReferenceTypeArgument or TargetType.MethodReferenceTypeArgument
            => new TypeArgumentTarget(Utils.ReadU2(data, ref offset), Utils.ReadU1(data, ref offset)),
            _ => throw new InvalidDataException($"Unknown target_type: {targetType}")
        };

        private static LocalVarTarget ReadLocalVarTarget(ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var table = new LocalVarTargetEntry[count];
            for (int i = 0; i < count; i++)
                table[i] = new LocalVarTargetEntry(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset));
            return new LocalVarTarget(table);
        }

        private static TypePathEntry[] ReadTypePath(ReadOnlySpan<byte> data, ref int offset)
        {
            byte count = Utils.ReadU1(data, ref offset);
            var path = new TypePathEntry[count];
            for (int i = 0; i < count; i++)
                path[i] = new TypePathEntry((TypePathKind)Utils.ReadU1(data, ref offset), Utils.ReadU1(data, ref offset));
            return path;
        }
    }
}
