using System.Text;

namespace JClassParser.JSpec.ClassFile.Parsers.Signature
{
    public enum WildcardIndicator { Extends, Super, Unbound, None }

    public enum TypeKind { Class, TypeVariable, Array, Base }

    public record class Generic(WildcardIndicator? WildcardIndicator, JavaType Type);

    public abstract record class JavaType(TypeKind TypeKind, string Identifier);
    public abstract record class ReferenceType(TypeKind TypeKind, string Identifier) :
        JavaType(TypeKind, Identifier);

    public record class ClassType(string Identifier, TypeArgument[]? TypeArguments, ClassType? NestedClass)
        : ReferenceType(TypeKind.Class, Identifier);

    public record class ArrayType(JavaType Type, int DimensionsCount)
        : ReferenceType(TypeKind.Array, Type.Identifier);

    public record class TypeVariable(string Identifier)
        : ReferenceType(TypeKind.TypeVariable, Identifier);

    public record class BaseType(string Identifier)
        : JavaType(TypeKind.Base, Identifier);

    public record class TypeArgument(WildcardIndicator WildcardIndicator, ReferenceType? ReferenceType);

    public record class TypeParameter(string Identifier, ReferenceType? ClassBound, ReferenceType[]? InterfaceBound);

    public class VoidDescriptor();

    internal static class SignatureUtils
    {
        public static TypeParameter ParseTypeParameter(string signature, ref int index)
        {
            StringBuilder identifierBuilder = new();
            
            for (; signature[index] != ':'; index++)
                identifierBuilder.Append(signature[index]);

            index++; // skip first :

            ReferenceType? classBound = ParseReferenceTypeSignature(signature, ref index);
            ReferenceType[]? interfaceBound = ParseInterfaceBounds(signature, ref index);

            return new TypeParameter(identifierBuilder.ToString(), classBound, interfaceBound);
        }

        private static ReferenceType[] ParseInterfaceBounds(string signature, ref int index)
        {
            List<ReferenceType> interfaceBounds = [];

            for (; signature[index] == ':';)
            {
                index++; // skip :
                interfaceBounds.Add(ParseReferenceTypeSignature(signature, ref index)!);
            }

            return [.. interfaceBounds];
        }

        public static TypeParameter[] ParseTypeParameters(string signature, ref int index)
        {
            index++; // skip <

            List<TypeParameter> typeParameters = [];

            for (; signature[index] != '>';)
                typeParameters.Add(ParseTypeParameter(signature, ref index));

            index++; // skip >

            return [.. typeParameters];
        }

        public static ClassType ParseClassTypeSignature(string signature, ref int index, bool inner = false)
        {
            StringBuilder identifierBuilder = new();
            TypeArgument[]? typeArguments = null;
            ClassType? nestedClass = null;


            if(!inner)
                index++; // skip L

            for (; signature[index] != ';';)
            {
                switch (signature[index])
                {
                    case '<':
                        typeArguments = ParseTypeArguments(signature, ref index);
                        break;
                    case '.':
                        index++; // skip .
                        nestedClass = ParseClassTypeSignature(signature, ref index, true);
                        break;
                    default:
                        identifierBuilder.Append(signature[index]);
                        index++;
                        break;
                }
            }

            if(!inner)
                index++; // skip ;

            return new ClassType(identifierBuilder.ToString(), typeArguments, nestedClass);
        }

        public static TypeArgument ParseTypeArgument(string signature, ref int index)
        {
            if (signature[index] == '*')
            {
                index++; // skip "unbound"
                return new TypeArgument(WildcardIndicator.Unbound, null);
            }

            WildcardIndicator wildcardIndicator = signature[index] switch
            {
                '+' => WildcardIndicator.Extends,
                '-' => WildcardIndicator.Super,
                _ => WildcardIndicator.None,
            };

            if (wildcardIndicator != WildcardIndicator.None)
                index++; // skip WildcardIndicator

            return new TypeArgument(wildcardIndicator, ParseReferenceTypeSignature(signature, ref index));
        }

        public static TypeArgument[] ParseTypeArguments(string signature, ref int index)
        {
            index++; // skip <

            List<TypeArgument> typeArguments = [];

            for (; signature[index] != '>';)
                typeArguments.Add(ParseTypeArgument(signature, ref index));

            index++; // skip >


            return [.. typeArguments];
        }

        public static ReferenceType? ParseReferenceTypeSignature(string signature, ref int index)
            => signature[index] switch
            {
                'L' => ParseClassTypeSignature(signature, ref index),
                'T' => ParseTypeVariableSignature(signature, ref index),
                '[' => ParseArrayTypeSignature(signature, ref index),
                _ => null
            };

        public static TypeVariable ParseTypeVariableSignature(string signature, ref int index)
        {
            StringBuilder identifierBuilder = new();

            index++; // skip T

            for (; signature[index] != ';'; index++)
                identifierBuilder.Append(signature[index]);

            index++; // skip ;

            return new TypeVariable(identifierBuilder.ToString());
        }

        public static ArrayType ParseArrayTypeSignature(string signature, ref int index)
        {
            StringBuilder arrayTypeBuilder = new();

            int dimensions = 0;

            for (; signature[index] == '['; index++)
                dimensions++;

            return new ArrayType(ParseJavaTypeSignature(signature, ref index), dimensions);
        }

        public static JavaType ParseJavaTypeSignature(string signature, ref int index)
            => signature[index] switch
            {
                'B' or 'C' or 'D' or 'F' or 'I' or 'J' or 'S' or 'Z' => new BaseType(signature[index++].ToString()),
                _ => ParseReferenceTypeSignature(signature, ref index)!
            };
    }
}
