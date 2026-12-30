using JClassParser.JSpec.ClassFile;
using System.Buffers.Binary;

namespace JClassParser.JSpec
{
    internal static class Utils
    {
        public static uint ReadU4(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = BinaryPrimitives.ReadUInt32BigEndian(data[offset..]);
            offset += 4;
            return result;
        }

        public static ushort ReadU2(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = BinaryPrimitives.ReadUInt16BigEndian(data[offset..]);
            offset += 2;
            return result;
        }

        public static byte ReadU1(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = data[offset];
            offset += 1;
            return result;
        }

        public static int ReadInteger(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = BinaryPrimitives.ReadInt32BigEndian(data[offset..]);
            offset += 4;
            return result;
        }

        public static float ReadFloat(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = BinaryPrimitives.ReadSingleBigEndian(data[offset..]);
            offset += 4;
            return result;
        }

        public static double ReadDouble(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = BinaryPrimitives.ReadDoubleBigEndian(data[offset..]);
            offset += 8;
            return result;
        }

        public static long ReadLong(ReadOnlySpan<byte> data, ref int offset)
        {
            var result = BinaryPrimitives.ReadInt64BigEndian(data[offset..]);
            offset += 8;
            return result;
        }

        public enum ModifiedUTF8LengthType
        {
            U2,
            U4
        }

        public static string DecodeModifiedUTF8(ReadOnlySpan<byte> data)
        {
            int offset = 0;
            char[] chars = new char[data.Length];
            int t = 0;

            while (offset < data.Length)
            {
                int b1 = data[offset++] & 0xff;
                if (b1 >> 4 <= 7)
                    chars[t++] = (char)b1;
                else if (b1 >> 4 >= 12 && b1 >> 4 <= 13)
                {
                    int b2 = data[offset++] & 0xff;
                    chars[t++] = (char)(((b1 & 0x1f) << 6) | (b2 & 0x3f));
                }
                else if (b1 >> 4 == 14)
                {
                    int b2 = data[offset++] & 0xff;
                    int b3 = data[offset++] & 0xff;
                    chars[t++] = (char)(((b1 & 0x0f) << 12) | ((b2 & 0x3f) << 6) | (b3 & 0x3f));
                }
            }
            return new string(chars, 0, t);
        }

        public static string ReadModifiedUTF8(ReadOnlySpan<byte> data, ref int offset, ModifiedUTF8LengthType lengthType = ModifiedUTF8LengthType.U2)
        {
            var length = lengthType switch
            {
                ModifiedUTF8LengthType.U2 => ReadU2(data, ref offset),
                ModifiedUTF8LengthType.U4 => ReadU4(data, ref offset),
                _ => throw new ArgumentException("Invalid length type.")
            };

            var result = DecodeModifiedUTF8(data.Slice(offset, (int)length));
            offset += (int)length;
            return result;
        }

        public static string? ResolveStringConstant(ConstantPoolInfo[] constantPool, ushort index)
        {

            if (index == 0)
                return null;

            if (constantPool[index] is not ConstantUtf8Info utf8Info)
                throw new ArgumentException("Provided arg is not ConstantUtf8Info.");

            return utf8Info.Value;
        }

        public static ConstantPoolInfo? ResolveConstant(ConstantPoolInfo[] constantPool, ushort index)
        {
            var result = constantPool[index];

            if (result.Tag == ConstantPoolTags.CONSTANT_String)
                result = constantPool[((ConstantStringInfo)result).StringIndex];

            return result;
        }

        public static ConstantValue? ResolveConstantValue(ConstantPoolInfo[] constantPool, ushort index)
        {
            if (index >= constantPool.Length)
                return null;

            return constantPool[index] switch
            {
                ConstantIntegerInfo i => i.Value,
                ConstantFloatInfo f => f.Value,
                ConstantLongInfo l => l.Value,
                ConstantDoubleInfo d => d.Value,
                ConstantStringInfo s => ((ConstantUtf8Info)constantPool[s.StringIndex]).Value,
                _ => null
            };
        }

        public static (string Name, string Descriptor) ResolveNameAndType(ConstantPoolInfo[] constantPool, ushort index)
        {
            var nat = (ConstantNameAndTypeInfo)constantPool[index];

            return (((ConstantUtf8Info)constantPool[nat.NameIndex]).Value, ((ConstantUtf8Info)constantPool[nat.DescriptorIndex]).Value);
        }

        public static string ResolveClassName(ConstantPoolInfo[] constantPool, ushort index)
            => ((ConstantUtf8Info)constantPool[((ConstantClassInfo)constantPool[index]).NameIndex]).Value;

        public static string? ResolveClassNameOrNull(ConstantPoolInfo[] constantPool, ushort index)
            => index == 0 ? null : ResolveClassName(constantPool, index);

        public static string ResolveModuleName(ConstantPoolInfo[] constantPool, ushort index)
            => ((ConstantUtf8Info)constantPool[((ConstantModuleInfo)constantPool[index]).NameIndex]).Value;

        public static string ResolvePackageName(ConstantPoolInfo[] constantPool, ushort index)
            => ((ConstantUtf8Info)constantPool[((ConstantPackageInfo)constantPool[index]).NameIndex]).Value;

        public static ConstantValue ResolveAnnotationConstantValue(ConstantPoolInfo[] constantPool, ushort index)
        {
            return constantPool[index] switch
            {
                ConstantIntegerInfo i => i.Value,
                ConstantFloatInfo f => f.Value,
                ConstantLongInfo l => l.Value,
                ConstantDoubleInfo d => d.Value,
                ConstantUtf8Info u => u.Value,
                var other => throw new InvalidDataException($"Unexpected constant pool entry {other.Tag} at index {index} in annotation element_value.")
            };
        }
    }
}
