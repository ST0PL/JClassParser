namespace JClassParser.JSpec.ClassFile.Parsers.Signature
{
    public union ReturnType(JavaType, VoidDescriptor);
    public union Throws(ClassType, TypeVariable);

    public record MethodSignature(TypeParameter[]? TypeParameters, JavaType[] ArgTypes, ReturnType ReturnType, Throws[]? Throws);
    public class MethodSignatureParser
    {
        public static MethodSignature Parse(string signature)
        {
            int index = 0;

            TypeParameter[]? typeParameters = null;

            if (signature[index] == '<')
                typeParameters = SignatureUtils.ParseTypeParameters(signature, ref index);

            List<JavaType> argTypes = [];

            index++; // skip (

            for (; signature[index] != ')';)
                argTypes.Add(SignatureUtils.ParseJavaTypeSignature(signature, ref index));

            index++; // skip )

            ReturnType returnType = signature[index] switch
            {
                'V' => new VoidDescriptor(),
                _ => SignatureUtils.ParseJavaTypeSignature(signature, ref index),
            };

            Throws[]? throws = null;

            if (signature.Length != index && signature[index] == '^')
                throws = ParseThrows(signature, ref index);

            return new MethodSignature(typeParameters, [..argTypes], returnType, throws);
        }

        private static Throws[] ParseThrows(string signature, ref int index)
        {
            List<Throws> throws = [];

            for (; index != signature.Length; )
                throws.Add(ParseThrow(signature, ref index));

            return [.. throws];
        }

        private static Throws ParseThrow(string signature, ref int index)
        {
            index++; // skip ^

            return signature[index] switch
            {
                'L' => SignatureUtils.ParseClassTypeSignature(signature, ref index),
                'T' => SignatureUtils.ParseTypeVariableSignature(signature, ref index),
                _ => throw new ArgumentException("Invalid type.")
            };
        }
    }
}
