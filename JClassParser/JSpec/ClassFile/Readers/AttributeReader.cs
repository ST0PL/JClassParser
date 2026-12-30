namespace JClassParser.JSpec.ClassFile.Readers
{
    internal static class AttributeReader
    {
        public static AttributeInfo[] Read(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            var length = Utils.ReadU2(data, ref offset);

            var attributes = new AttributeInfo[length];

            for(int i = 0; i < length; i++)
            {
                var name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset));
                var attributeLength = (int)Utils.ReadU4(data, ref offset);
                var end = offset + attributeLength;

                var payload = data[offset..end];

                offset += attributeLength;

                attributes[i] = ParseAttribute(name, constantPool, payload);
            }

            return attributes;
        }

        private static AttributeInfo ParseAttribute(string? name, ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            return name switch
            {
                "ConstantValue" => new ConstantValueAttribute(Utils.ResolveConstantValue(constantPool, Utils.ReadU2(data, ref offset))!.Value),
                "Code" => CodeAttributeReader.Read(constantPool, data),
                "StackMapTable" => CodeAttributeReader.ReadStackMapTable(constantPool, data),
                "Exceptions" => new ExceptionsAttribute(ReadClassNames(constantPool, data, ref offset)),
                "InnerClasses" => ReadInnerClasses(constantPool, data),
                "EnclosingMethod" => ReadEnclosingMethod(constantPool, data),
                "Synthetic" => new SyntheticAttribute(),
                "Signature" => new SignatureAttribute(Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!),
                "SourceFile" => new SourceFileAttribute(Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!),
                "SourceDebugExtension" => new SourceDebugExtensionAttribute(Utils.DecodeModifiedUTF8(data)),
                "LineNumberTable" => ReadLineNumberTable(data),
                "LocalVariableTable" => ReadLocalVariableTable(constantPool, data),
                "LocalVariableTypeTable" => ReadLocalVariableTypeTable(constantPool, data),
                "Deprecated" => new DeprecatedAttribute(),

                "RuntimeVisibleAnnotations" => new RuntimeVisibleAnnotationsAttribute(AnnotationReader.ReadAnnotations(constantPool, data, ref offset)),
                "RuntimeInvisibleAnnotations" => new RuntimeInvisibleAnnotationsAttribute(AnnotationReader.ReadAnnotations(constantPool, data, ref offset)),
                "RuntimeVisibleParameterAnnotations" => new RuntimeVisibleParameterAnnotationsAttribute(AnnotationReader.ReadParameterAnnotations(constantPool, data, ref offset)),
                "RuntimeInvisibleParameterAnnotations" => new RuntimeInvisibleParameterAnnotationsAttribute(AnnotationReader.ReadParameterAnnotations(constantPool, data, ref offset)),
                "RuntimeVisibleTypeAnnotations" => new RuntimeVisibleTypeAnnotationsAttribute(AnnotationReader.ReadTypeAnnotations(constantPool, data, ref offset)),
                "RuntimeInvisibleTypeAnnotations" => new RuntimeInvisibleTypeAnnotationsAttribute(AnnotationReader.ReadTypeAnnotations(constantPool, data, ref offset)),
                "AnnotationDefault" => new AnnotationDefaultAttribute(AnnotationReader.ReadElementValue(constantPool, data, ref offset)),

                "BootstrapMethods" => ReadBootstrapMethods(constantPool, data),
                "MethodParameters" => ReadMethodParameters(constantPool, data),

                "Module" => ModuleAttributeReader.ReadModule(constantPool, data),
                "ModulePackages" => new ModulePackagesAttribute(ReadPackageNames(constantPool, data, ref offset)),
                "ModuleMainClass" => new ModuleMainClassAttribute(Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset))),
                "NestHost" => new NestHostAttribute(Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset))),
                "NestMembers" => new NestMembersAttribute(ReadClassNames(constantPool, data, ref offset)),
                "Record" => ReadRecord(constantPool, data),
                "PermittedSubclasses" => new PermittedSubclassesAttribute(ReadClassNames(constantPool, data, ref offset)),

                _ => new UnknownAttributeInfo(name ?? string.Empty, data.ToArray())
            };
        }

        private static string[] ReadClassNames(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var result = new string[count];
            for (int i = 0; i < count; i++)
                result[i] = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset));
            return result;
        }

        private static string[] ReadPackageNames(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data, ref int offset)
        {
            ushort count = Utils.ReadU2(data, ref offset);
            var result = new string[count];
            for (int i = 0; i < count; i++)
                result[i] = Utils.ResolvePackageName(constantPool, Utils.ReadU2(data, ref offset));
            return result;
        }

        private static InnerClassesAttribute ReadInnerClasses(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var entries = new InnerClassEntry[count];
            for (int i = 0; i < count; i++)
            {
                string inner = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset));
                string? outer = Utils.ResolveClassNameOrNull(constantPool, Utils.ReadU2(data, ref offset));
                string? name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset));
                var flags = (InnerClassAccessFlags)Utils.ReadU2(data, ref offset);
                entries[i] = new InnerClassEntry(inner, outer, name, flags);
            }
            return new InnerClassesAttribute(entries);
        }

        private static EnclosingMethodAttribute ReadEnclosingMethod(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            string className = Utils.ResolveClassName(constantPool, Utils.ReadU2(data, ref offset));
            ushort methodIndex = Utils.ReadU2(data, ref offset);
            if (methodIndex == 0)
                return new EnclosingMethodAttribute(className, (null, null));

            var (methodName, methodDescriptor) = Utils.ResolveNameAndType(constantPool, methodIndex);
            return new EnclosingMethodAttribute(className, (methodName, methodDescriptor));
        }

        //+
        private static LineNumberTableAttribute ReadLineNumberTable(ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var entries = new LineNumberEntry[count];
            for (int i = 0; i < count; i++)
                entries[i] = new LineNumberEntry(Utils.ReadU2(data, ref offset), Utils.ReadU2(data, ref offset));
            return new LineNumberTableAttribute(entries);
        }

        //+
        private static LocalVariableTableAttribute ReadLocalVariableTable(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var entries = new LocalVariableEntry[count];
            for (int i = 0; i < count; i++)
            {
                ushort startPc = Utils.ReadU2(data, ref offset);
                ushort length = Utils.ReadU2(data, ref offset);
                string name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                string desc = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                ushort index = Utils.ReadU2(data, ref offset);
                entries[i] = new LocalVariableEntry(startPc, length, name, desc, index);
            }
            return new LocalVariableTableAttribute(entries);
        }

        private static LocalVariableTypeTableAttribute ReadLocalVariableTypeTable(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var entries = new LocalVariableTypeEntry[count];
            for (int i = 0; i < count; i++)
            {
                ushort startPc = Utils.ReadU2(data, ref offset);
                ushort length = Utils.ReadU2(data, ref offset);
                string name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                string sig = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                ushort index = Utils.ReadU2(data, ref offset);
                entries[i] = new LocalVariableTypeEntry(startPc, length, name, sig, index);
            }
            return new LocalVariableTypeTableAttribute(entries);
        }

        private static BootstrapMethodsAttribute ReadBootstrapMethods(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var entries = new BootstrapMethodEntry[count];
            for (int i = 0; i < count; i++)
            {
                ushort methodRef = Utils.ReadU2(data, ref offset);
                ushort argCount = Utils.ReadU2(data, ref offset);
                var args = new ConstantPoolInfo[argCount];
                for (int j = 0; j < argCount; j++)
                    args[j] = Utils.ResolveConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                entries[i] = new BootstrapMethodEntry(methodRef, args);
            }
            return new BootstrapMethodsAttribute(entries);
        }

        private static MethodParametersAttribute ReadMethodParameters(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            byte count = Utils.ReadU1(data, ref offset);
            var entries = new MethodParameterEntry[count];
            for (int i = 0; i < count; i++)
            {
                string? name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset));
                var flags = (ParameterAccessFlags)Utils.ReadU2(data, ref offset);
                entries[i] = new MethodParameterEntry(name, flags);
            }
            return new MethodParametersAttribute(entries);
        }

        private static RecordAttribute ReadRecord(ConstantPoolInfo[] constantPool, ReadOnlySpan<byte> data)
        {
            int offset = 0;
            ushort count = Utils.ReadU2(data, ref offset);
            var components = new RecordComponentInfo[count];
            for (int i = 0; i < count; i++)
            {
                string name = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                string desc = Utils.ResolveStringConstant(constantPool, Utils.ReadU2(data, ref offset))!;
                var attrs = Read(constantPool, data, ref offset);
                components[i] = new RecordComponentInfo(name, desc, attrs);
            }
            return new RecordAttribute(components);
        }
    }
}
