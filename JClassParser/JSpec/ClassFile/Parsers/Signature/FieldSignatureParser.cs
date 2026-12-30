namespace JClassParser.JSpec.ClassFile.Parsers.Signature
{
    public class FieldSignatureParser
    {
        public record FieldSignature(ReferenceType Type);

        public static FieldSignature Parse(string signature)
        {
            int index = 0;
            return new FieldSignature(SignatureUtils.ParseReferenceTypeSignature(signature, ref index)!);
        }
    }
}
