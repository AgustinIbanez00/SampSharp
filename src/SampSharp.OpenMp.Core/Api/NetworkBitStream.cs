using System.Numerics;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="NetworkBitStream" /> interface. It is used for
/// reading and writing the payload of network packets and RPCs in <see cref="ISingleNetworkInEventHandler" />,
/// <see cref="INetworkInEventHandler" /> and their outgoing counterparts.
/// </summary>
[OpenMpApi]
public readonly partial struct NetworkBitStream
{
    /// <summary>Reads a single bit as a <see cref="bool" />.</summary>
    public partial bool ReadBIT(out bool value);

    /// <summary>Reads an unsigned 8-bit integer.</summary>
    public partial bool ReadUINT8(out byte value);

    /// <summary>Reads an unsigned 16-bit integer.</summary>
    public partial bool ReadUINT16(out ushort value);

    /// <summary>Reads an unsigned 32-bit integer.</summary>
    public partial bool ReadUINT32(out uint value);

    /// <summary>Reads an unsigned 64-bit integer.</summary>
    public partial bool ReadUINT64(out ulong value);

    /// <summary>Reads a signed 8-bit integer.</summary>
    public partial bool ReadINT8(out sbyte value);

    /// <summary>Reads a signed 16-bit integer.</summary>
    public partial bool ReadINT16(out short value);

    /// <summary>Reads a signed 32-bit integer.</summary>
    public partial bool ReadINT32(out int value);

    /// <summary>Reads a signed 64-bit integer.</summary>
    public partial bool ReadINT64(out long value);

    /// <summary>Reads a 32-bit floating point value.</summary>
    public partial bool ReadFLOAT(out float value);

    /// <summary>Reads a 64-bit floating point value.</summary>
    public partial bool ReadDOUBLE(out double value);

    /// <summary>Reads a 2-component vector.</summary>
    public partial bool ReadVEC2(out Vector2 value);

    /// <summary>Reads a 3-component vector.</summary>
    public partial bool ReadVEC3(out Vector3 value);

    /// <summary>Reads a 4-component vector.</summary>
    public partial bool ReadVEC4(out Vector4 value);

    /// <summary>Writes a single bit from a <see cref="bool" />.</summary>
    public partial void WriteBIT(bool value);

    /// <summary>Writes an unsigned 8-bit integer.</summary>
    public partial void WriteUINT8(byte value);

    /// <summary>Writes an unsigned 16-bit integer.</summary>
    public partial void WriteUINT16(ushort value);

    /// <summary>Writes an unsigned 32-bit integer.</summary>
    public partial void WriteUINT32(uint value);

    /// <summary>Writes an unsigned 64-bit integer.</summary>
    public partial void WriteUINT64(ulong value);

    /// <summary>Writes a signed 8-bit integer.</summary>
    public partial void WriteINT8(sbyte value);

    /// <summary>Writes a signed 16-bit integer.</summary>
    public partial void WriteINT16(short value);

    /// <summary>Writes a signed 32-bit integer.</summary>
    public partial void WriteINT32(int value);

    /// <summary>Writes a signed 64-bit integer.</summary>
    public partial void WriteINT64(long value);

    /// <summary>Writes a 32-bit floating point value.</summary>
    public partial void WriteFLOAT(float value);

    /// <summary>Writes a 64-bit floating point value.</summary>
    public partial void WriteDOUBLE(double value);

    /// <summary>Writes a 2-component vector.</summary>
    public partial void WriteVEC2(Vector2 value);

    /// <summary>Writes a 3-component vector.</summary>
    public partial void WriteVEC3(Vector3 value);

    /// <summary>Writes a 4-component vector.</summary>
    public partial void WriteVEC4(Vector4 value);

    /// <summary>Resets the read pointer to the start of the stream.</summary>
    public partial void ResetReadPointer();

    /// <summary>Resets the write pointer to the start of the stream.</summary>
    public partial void ResetWritePointer();

    /// <summary>Skips <paramref name="numberOfBits" /> bits that are not intended to be read.</summary>
    [OpenMpApiFunction("IgnoreBits")]
    public partial void IgnoreBits(int numberOfBits);

    /// <summary>Gets the current read pointer offset, in bits.</summary>
    [OpenMpApiFunction("GetReadOffset")]
    public partial int GetReadOffset();

    /// <summary>Sets the current read pointer offset, in bits.</summary>
    [OpenMpApiFunction("SetReadOffset")]
    public partial void SetReadOffset(int offset);

    /// <summary>Gets the current write pointer offset (number of bits used), in bits.</summary>
    [OpenMpApiFunction("GetWriteOffset")]
    public partial int GetWriteOffset();

    /// <summary>Sets the current write pointer offset, in bits.</summary>
    [OpenMpApiFunction("SetWriteOffset")]
    public partial void SetWriteOffset(int offset);

    /// <summary>Gets the number of bits that have not yet been read.</summary>
    [OpenMpApiFunction("GetNumberOfUnreadBits")]
    public partial int GetNumberOfUnreadBits();
}
