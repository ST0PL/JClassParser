using JClassParser.JSpec.ClassFile.Parsers.Signature;
using System.Text;

namespace JClassParser.JSpec.ClassFile.Formatters
{
    public static class FormatUtils
    {
        #region Signature
        public static string FormatClassType(ClassType classType)
        {
            StringBuilder result = new();
            result.Append(classType.Identifier);

            if (classType.TypeArguments != null)
                result.Append(FormatTypeArguments(classType.TypeArguments));

            if (classType.NestedClass is not null)
                result.Append($".{FormatClassType(classType.NestedClass)}");

            return result.ToString();
        }

        public static string FormatArrayType(ArrayType arrayType)
            => FormatJavaType(arrayType.Type) + string.Concat(Enumerable.Repeat("[]", arrayType.DimensionsCount));

        public static string FormatReferenceType(ReferenceType referenceType)
            => referenceType switch
            {
                ClassType ct => FormatClassType(ct),
                ArrayType at => FormatArrayType(at),
                TypeVariable tv => tv.Identifier,
                _ => throw new ArgumentException("Invalid type.")
            };
        public static string FormatJavaType(JavaType javaType)
            => javaType switch
            {
                ReferenceType rt => FormatReferenceType(rt),
                BaseType bt => FormatBaseType(bt.Identifier),
                _ => throw new ArgumentException("Invalid type.")
            };

        public static string FormatBaseType(string descriptor)
            => descriptor switch
            {
                "B" => "byte",
                "C" => "char",
                "D" => "double",
                "F" => "float",
                "I" => "int",
                "J" => "long",
                "S" => "short",
                "Z" => "boolean",
                _ => throw new ArgumentException("Invalid type.")
            };
        public static string FormatTypeArguments(TypeArgument[] typeArguments)
        {
            StringBuilder result = new();

            result.Append('<');

            List<string> wildcards = [];

            foreach (var ta in typeArguments)
            {
                switch (ta.WildcardIndicator)
                {
                    case WildcardIndicator.Extends:
                        wildcards.Add($"? extends {FormatReferenceType(ta.ReferenceType!)}");
                        break;
                    case WildcardIndicator.Super:
                        wildcards.Add($"? super {FormatReferenceType(ta.ReferenceType!)}");
                        break;
                    case WildcardIndicator.Unbound:
                        wildcards.Add("?");
                        break;
                    case WildcardIndicator.None:
                        wildcards.Add(FormatReferenceType(ta.ReferenceType!));
                        break;
                }
            }

            result.Append(string.Join(", ", wildcards));

            result.Append('>');

            return result.ToString();
        }

        public static string FormatTypeParameters(TypeParameter[] typeParameters)
        {
            List<string> formattedTps = [];

            List<string> referenceTypes = [];

            foreach (var tp in typeParameters)
            {
                StringBuilder formattedTp = new();
                formattedTp.Append(tp.Identifier);

                if (tp.ClassBound is not null && tp.ClassBound.Identifier != "java/lang/Object")
                    referenceTypes.Add(FormatReferenceType(tp.ClassBound));

                if(tp.InterfaceBound is not null)
                    foreach (var iface in tp.InterfaceBound)
                        referenceTypes.Add(FormatReferenceType(iface));

                if (referenceTypes.Count > 0)
                    formattedTp.Append($" extends {string.Join(" & ", referenceTypes)}");
                
                formattedTps.Add(formattedTp.ToString());

                referenceTypes.Clear();
            }

            return $"<{string.Join(", ", formattedTps)}>";
        }

        #endregion

        #region Descriptor

        public static string ExtractType(string descriptor, ref int index)
            => descriptor[index] switch
            {
                'L' => ExtractReference(descriptor, ref index),
                '[' => ExtractFormattedArray(descriptor, ref index),
                'V' => "void",
                _ => FormatBaseType(new string(descriptor[index++], 1))
            };

        public static string ExtractReference(string descriptor, ref int index)
        {
            StringBuilder result = new();
            
            index++; // skip L

            for (; descriptor[index] != ';'; index++)
                result.Append(descriptor[index]);

            index++; // skip ;

            return result.ToString();
        }

        public static string ExtractFormattedArray(string descriptor, ref int index)
        {
            int dimensionsCount = descriptor.Count('[');
            string dimensions = string.Concat(Enumerable.Repeat("[]", dimensionsCount));

            index += dimensionsCount;

            return ExtractType(descriptor, ref index) + dimensions;
        }

        #endregion
    }
}
