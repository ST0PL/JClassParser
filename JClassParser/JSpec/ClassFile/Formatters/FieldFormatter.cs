using JClassParser.JSpec.ClassFile.Parsers.Signature;

namespace JClassParser.JSpec.ClassFile.Formatters
{
    public static class FieldFormatter
    {
        public static string Format(FieldInfo field)
        {
            var modifiers = FormatAccessModifier(field.AccessFlags);
            var sig = field.Attributes.Where(a => a is SignatureAttribute).OfType<SignatureAttribute>().FirstOrDefault();

            if (sig is not null)
                return $"{modifiers}{FormatFieldBySignature(field, sig.Signature)};";

            return $"{modifiers}{FormatFieldByDescriptor(field)};";
        }

        private static string FormatFieldBySignature(FieldInfo field, string signature)
        {
            var parsedSignature = FieldSignatureParser.Parse(signature);

            return $"{FormatUtils.FormatReferenceType(parsedSignature.Type).Replace("/", ".")} {field.Name}{FormatAssignment(field)}";
        }

        private static string FormatFieldByDescriptor(FieldInfo field)
        {
            int index = 0;

            return $"{FormatUtils.ExtractType(field.Descriptor, ref index).Replace("/", ".")} {field.Name}{FormatAssignment(field)}";
        }

        private static string? FormatAssignment(FieldInfo field)
        {
            ConstantValueAttribute? cv = field.Attributes.Where(a => a is ConstantValueAttribute).OfType<ConstantValueAttribute>().FirstOrDefault();

            string? assignment = null;

            if (cv is not null)
                assignment = " = " + cv.Value switch
                {
                    string => $"\"{cv.Value.Value}\"",
                    _ => cv.Value.Value.ToString()
                };

            return assignment;
        }

        private static string FormatAccessModifier(FieldAccessFlags fieldAccessFlags)
        {
            List<string> modifiers = [];

            if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_PUBLIC))
                modifiers.Add("public ");
            else if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_PROTECTED))
                modifiers.Add("protected ");
            else if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_PRIVATE))
                modifiers.Add("private ");

            if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_STATIC))
                modifiers.Add("static ");

            if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_FINAL))
                modifiers.Add("final ");

            if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_TRANSIENT))
                modifiers.Add("transient ");

            if (fieldAccessFlags.HasFlag(FieldAccessFlags.ACC_VOLATILE))
                modifiers.Add("volatile ");

            return string.Join("", modifiers);
        }
    }
}
