using System.Buffers.Binary;
using System.IO;
using Xunit;

namespace Fm27Bridge.Tests;

public class MachOFatTests
{
    private const uint CpuX86_64 = 0x01000007;
    private const uint CpuArm64 = 0x0100000C;

    private static byte[] Fat(params (uint CpuType, byte[] Body)[] archs)
    {
        var tableEnd = 8 + 20 * archs.Length;
        var bytes = new byte[tableEnd + archs.Sum(a => a.Body.Length)];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, 0xCAFEBABE);
        BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(4), (uint)archs.Length);
        var offset = tableEnd;
        for (var i = 0; i < archs.Length; i++)
        {
            var entry = bytes.AsSpan(8 + 20 * i);
            BinaryPrimitives.WriteUInt32BigEndian(entry, archs[i].CpuType);
            BinaryPrimitives.WriteUInt32BigEndian(entry[8..], (uint)offset);
            BinaryPrimitives.WriteUInt32BigEndian(entry[12..], (uint)archs[i].Body.Length);
            archs[i].Body.CopyTo(bytes.AsSpan(offset));
            offset += archs[i].Body.Length;
        }
        return bytes;
    }

    public static IEnumerable<object[]> Cases()
    {
        var universal = Fat((CpuX86_64, new byte[] { 0x11, 0x22 }), (CpuArm64, new byte[] { 0xAA, 0xBB, 0xCC }));
        var x86Only = Fat((CpuX86_64, new byte[] { 0x11, 0x22 }));
        // The arm64 entry at index 1 declares 16 bytes from offset 0x32 of a 53-byte file.
        var oversize = universal.ToArray();
        BinaryPrimitives.WriteUInt32BigEndian(oversize.AsSpan(8 + 20 + 12), 16);

        yield return new object[] { "arm64 entry returns its own bytes", universal, new byte[] { 0xAA, 0xBB, 0xCC }, null };
        yield return new object[] { "thin Mach-O returns unchanged", new byte[] { 0xCF, 0xFA, 0xED, 0xFE, 0x0C, 0, 0, 1 }, new byte[] { 0xCF, 0xFA, 0xED, 0xFE, 0x0C, 0, 0, 1 }, null };
        yield return new object[] { "no arm64 entry fails", x86Only, null, "fat Mach-O has no arm64 slice" };
        yield return new object[] { "table past the end of the file fails", universal[..40], null, "fat_arch table of 2 entries runs past the end of the file" };
        yield return new object[] { "slice past the end of the file fails", oversize, null, "arm64 slice at 0x32 of 16 bytes runs past the end of the file" };
        yield return new object[] { "64-bit fat header fails", new byte[] { 0xCA, 0xFE, 0xBA, 0xBF, 0, 0, 0, 0 }, null, "64-bit fat Mach-O headers are not supported" };
        yield return new object[] { "short fat header fails", new byte[] { 0xCA, 0xFE, 0xBA, 0xBE, 0, 0 }, null, "fat Mach-O header is truncated" };
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Arm64SliceReturnsTheArm64BytesOrReportsWhyItCannot(string description, byte[] binary, byte[] expected, string error)
    {
        if (error is null)
            Assert.Equal(expected, MachOFat.Arm64Slice(binary));
        else
            Assert.Equal(error, Assert.Throws<InvalidDataException>(() => MachOFat.Arm64Slice(binary)).Message);
    }
}
