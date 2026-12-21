using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Scanning.Metadata.Gathering;

namespace SkyCD.Plugin.Metadata.Hash.Tests;

/// <summary>Reads a fixed byte array in bounded pieces, optionally ending before the declared length.</summary>
internal sealed class TestHashStream(byte[] data, int maxReadBytes = int.MaxValue, bool truncate = false)
    : MemoryStream(truncate ? data[..^1] : data, writable: false)
{
    public int LargestRequestedCount { get; private set; }
    public int ReadCount { get; private set; }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ReadCount++;
        LargestRequestedCount = Math.Max(LargestRequestedCount, buffer.Length);
        return base.ReadAsync(buffer[..Math.Min(maxReadBytes, buffer.Length)], cancellationToken);
    }
}

internal sealed class RecordingProgress : IProgress<MediaProgress>
{
    public System.Collections.Generic.List<double> Fractions { get; } = [];

    public void Report(MediaProgress value) => Fractions.Add(value.Fraction);
}
