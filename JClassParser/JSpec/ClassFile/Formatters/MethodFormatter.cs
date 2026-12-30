using JClassParser.JSpec.ClassFile.Parsers.Signature;

namespace JClassParser.JSpec.ClassFile.Formatters
{
    public class MethodFormatter
    {
        public static string Format(ClassFile klass, MethodInfo method)
        {
            if (method.Name == "<clinit>")
                return "static {}";

            var modifiers = FormatAccessModifier(method.AccessFlags);
            var sig = method.Attributes.Where(a => a is SignatureAttribute).OfType<SignatureAttribute>().FirstOrDefault();

            if (sig is not null)
                return $"{modifiers}{FormatMethodBySignature(klass, method, sig.Signature)};";

            return $"{modifiers}{FormatMethodByDescriptor(klass, method)};";
        }

        private static string FormatMethodBySignature(ClassFile klass, MethodInfo method, string signature)
        {
            var parsedSignature = MethodSignatureParser.Parse(signature);

            string? formattedTypeParameters = null;

            if (parsedSignature.TypeParameters != null)
                formattedTypeParameters = FormatUtils.FormatTypeParameters(parsedSignature.TypeParameters).Replace("/", ".") + " ";

            List<string> argTypes = [];

            foreach (var at in parsedSignature.ArgTypes)
                argTypes.Add(FormatUtils.FormatJavaType(at).Replace("/", "."));

            if (method.AccessFlags.HasFlag(MethodAccessFlags.ACC_VARARGS))
                argTypes[^1] = ToVarArgs(argTypes[^1]);

            string? throws = parsedSignature.Throws is null ? null : " " + FormatThrows(parsedSignature.Throws);

            if (method.Name == "<init>")
                return $"{klass.ThisClass.Split("/")[^1]}({string.Join(", ", argTypes.Select((t, i) => $"{t} arg{i}"))}){throws}";

            var formattedReturnType = FormatReturnType(parsedSignature.ReturnType) + " ";

            return $"{formattedTypeParameters}{formattedReturnType}{method.Name}({string.Join(", ", argTypes.Select((t, i) => $"{t} arg{i}"))}){throws}";
        }

        private static string ToVarArgs(string formattedType)
        {
            if (formattedType.EndsWith("[][]"))
                formattedType = formattedType[..^2];
            return formattedType + "...";
        }

        private static string FormatMethodByDescriptor(ClassFile klass, MethodInfo method)
        {
            List<string> argTypes = [];

            int index = 1; // skip (

            for (; method.Descriptor[index] != ')'; )
                argTypes.Add(FormatUtils.ExtractType(method.Descriptor, ref index).Replace("/", "."));

            index++; // skip )

            if (method.Name == "<init>")
                return $"{klass.ThisClass.Split("/")[^1]}({string.Join(", ", argTypes.Select((t, i) => $"{t} arg{i}"))})";

            string returnType = FormatUtils.ExtractType(method.Descriptor, ref index).Replace("/", ".");
            
            return $"{returnType} {method.Name}({string.Join(", ", argTypes.Select((t, i) => $"{t} arg{i}"))})";
        }

        private static string FormatReturnType(ReturnType returnType)
            => returnType switch
            {
                JavaType jt => FormatUtils.FormatJavaType(jt).Replace("/", "."),
                VoidDescriptor => "void"
            };


        private static string FormatThrows(Throws[] throws)
        {

            List<string> types = [];

            foreach (var thr in throws)
            {
                var type = thr switch
                {
                    ClassType ct => FormatUtils.FormatClassType(ct),
                    TypeVariable tv => tv.Identifier
                };

                types.Add(type.Replace("/", "."));
            }

            return $"throws {string.Join(", ", types)}";
        }


        private static string FormatAccessModifier(MethodAccessFlags methodAccessFlags)
        {
            List<string> modifiers = [];

            if (methodAccessFlags.HasFlag(MethodAccessFlags.ACC_PUBLIC))
                modifiers.Add("public ");
            else if(methodAccessFlags.HasFlag(MethodAccessFlags.ACC_PROTECTED))
                modifiers.Add("protected ");
            else if(methodAccessFlags.HasFlag(MethodAccessFlags.ACC_PRIVATE))
                modifiers.Add("private ");

            if(methodAccessFlags.HasFlag(MethodAccessFlags.ACC_ABSTRACT))
                modifiers.Add("abstract ");

            if (methodAccessFlags.HasFlag(MethodAccessFlags.ACC_STATIC))
                modifiers.Add("static ");

            if (methodAccessFlags.HasFlag(MethodAccessFlags.ACC_FINAL))
                modifiers.Add("final ");

            if(methodAccessFlags.HasFlag(MethodAccessFlags.ACC_SYNCHRONIZED))
                modifiers.Add("synchronized ");

            if (methodAccessFlags.HasFlag(MethodAccessFlags.ACC_NATIVE))
                modifiers.Add("native ");

            if (methodAccessFlags.HasFlag(MethodAccessFlags.ACC_STRICT))
                modifiers.Add("strictfp ");

            return string.Join("", modifiers);
        }
    }
}