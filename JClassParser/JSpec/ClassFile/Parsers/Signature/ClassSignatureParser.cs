namespace JClassParser.JSpec.ClassFile.Parsers.Signature
{
    internal class ClassSignatureParser
    {
        public record ClassSignature(TypeParameter[]? TypeParameters, ClassType SuperClassSignature, ClassType[] SuperInterfaceSignatures);

        public static ClassSignature Parse(string signature)
        {
            int index = 0;

            TypeParameter[]? typeParameters = null;

            if (signature[index] == '<')
                typeParameters = SignatureUtils.ParseTypeParameters(signature, ref index);

            ClassType superclassSignature = SignatureUtils.ParseClassTypeSignature(signature, ref index);
            List<ClassType> superInterfaceSignature = [];

            for (; index != signature.Length;)
                superInterfaceSignature.Add(SignatureUtils.ParseClassTypeSignature(signature, ref index));

            return new(typeParameters, superclassSignature, [.. superInterfaceSignature]);
        }
    }
}
