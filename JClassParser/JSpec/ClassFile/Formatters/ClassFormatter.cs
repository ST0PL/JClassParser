using JClassParser.JSpec.ClassFile.Parsers.Signature;
using System.Text;

namespace JClassParser.JSpec.ClassFile.Formatters
{
    public static class ClassFormatter
    {
        public static string Format(ClassFile klass)
        {
            StringBuilder klassBuilder = new();

            klassBuilder.AppendLine(FormatHeader(klass));
            klassBuilder.AppendLine("{");

            foreach (var field in klass.Fields)
                klassBuilder.AppendLine($"\t{FieldFormatter.Format(field)}");

            klassBuilder.AppendLine();

            foreach (var method in klass.Methods)
                klassBuilder.AppendLine($"\t{MethodFormatter.Format(klass, method)}");

            klassBuilder.AppendLine("}");

            return klassBuilder.ToString();
        }

        public static string FormatHeader(ClassFile klass)
        {
            var modifiers = FormatAccessModifier(klass.AccessFlags);
            var sig = klass.Attributes.Where(a => a is SignatureAttribute).OfType<SignatureAttribute>().FirstOrDefault();

            if (sig is not null)
                return $"{modifiers}{FormatClassHeaderBySignature(klass, sig.Signature)}";

            return $"{modifiers}{FormatClassHeader(klass)}";
        }

        private static string FormatClassHeaderBySignature(ClassFile klass, string signature)
        {
            var parsedSignature = ClassSignatureParser.Parse(signature);

            string? formattedTypeParameters = null;

            if (parsedSignature.TypeParameters != null)
                formattedTypeParameters = FormatUtils.FormatTypeParameters(parsedSignature.TypeParameters).Replace("/", ".");

            string? extends = null;
            if (parsedSignature.SuperClassSignature.Identifier != "java/lang/Object")
                extends = $" extends {FormatUtils.FormatClassType(parsedSignature.SuperClassSignature).Replace("/", ".")}";

            string? implements = null;
            if (parsedSignature.SuperInterfaceSignatures.Length > 0)
                implements = $" implements {string.Join(", ", parsedSignature.SuperInterfaceSignatures.Select(si => FormatUtils.FormatClassType(si).Replace("/", ".")))}";

            return $"class {klass.ThisClass.Replace("/", ".")}{formattedTypeParameters}{extends}{implements}";
        }

        private static string FormatClassHeader(ClassFile klass)
        {
            string? extends = null;
            if (klass.SuperClass is not null && klass.SuperClass != "java/lang/Object")
                extends = $" extends {klass.SuperClass.Replace("/", ".")}";

            string? implements = null;
            if (klass.Interfaces.Length > 0)
                implements = $" implements {string.Join(", ", klass.Interfaces)}".Replace("/", ".");

            return $"{klass.ThisClass.Replace("/", ".")}{extends}{implements}";
        }

        private static string FormatAccessModifier(ClassAccessFlags classAccessFlags)
        {
            List<string> modifiers = [];

            if (classAccessFlags.HasFlag(ClassAccessFlags.ACC_PUBLIC))
                modifiers.Add("public ");

            if (classAccessFlags.HasFlag(ClassAccessFlags.ACC_ABSTRACT))
                modifiers.Add("abstract ");

            if (classAccessFlags.HasFlag(ClassAccessFlags.ACC_FINAL))
                modifiers.Add("final ");

            return string.Join("", modifiers);
        }
    }
}
