using System.Buffers.Binary;
using System.IO;

public static class MachOFat
{
    private const uint FatMagic = 0xCAFEBABE;
    private const uint FatMagic64 = 0xCAFEBABF;
    private const uint CpuTypeArm64 = 0x0100000C;
    private const int FatArchSize = 20;

    /// Returns the arm64 slice of a universal Mach-O, or the input when it holds one architecture.
    public static byte[] Arm64Slice(byte[] binary)
    {
        if (binary.Length < 4) return binary;
        var magic = BinaryPrimitives.ReadUInt32BigEndian(binary);
        if (magic == FatMagic64) throw new InvalidDataException("64-bit fat Mach-O headers are not supported");
        if (magic != FatMagic) return binary;
        if (binary.Length < 8) throw new InvalidDataException("fat Mach-O header is truncated");
        var count = BinaryPrimitives.ReadUInt32BigEndian(binary.AsSpan(4));
        var tableEnd = 8 + FatArchSize * (long)count;
        if (tableEnd > binary.Length) throw new InvalidDataException($"fat_arch table of {count} entries runs past the end of the file");
        for (var i = 0; i < count; i++)
        {
            var entry = binary.AsSpan(8 + FatArchSize * i, FatArchSize);
            if (BinaryPrimitives.ReadUInt32BigEndian(entry) != CpuTypeArm64) continue;
            var offset = BinaryPrimitives.ReadUInt32BigEndian(entry[8..]);
            var size = BinaryPrimitives.ReadUInt32BigEndian(entry[12..]);
            if (offset + (long)size > binary.Length) throw new InvalidDataException($"arm64 slice at 0x{offset:X} of {size} bytes runs past the end of the file");
            return binary.AsSpan((int)offset, (int)size).ToArray();
        }
        throw new InvalidDataException("fat Mach-O has no arm64 slice");
    }
}
