using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.Hash.Models;
using SkyCD.Plugin.Metadata.Hash.Parsing;

namespace SkyCD.Plugin.Metadata.Hash;

public sealed class HashMetadataPlugin : IMetadataGatherer
{
    public string SourceId => Descriptor.Schema.Id;
    public string DisplayName => "Hash Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public MediaDescriptor FileDescriptor => Descriptor;

    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input) =>
        input.File is not null && input.FileSource is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, string> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Success(SourceId, null, NoFacts));

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, string> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        var data = await ExtractAsync(input.File!, input.FileSource!, input.Progress, cancellationToken).ConfigureAwait(false);
        return new MetadataGatheringResult(SourceId, null, true, NoFacts, null) { Extraction = data };
    }

    private static readonly IReadOnlyDictionary<string, string> NoFacts = new Dictionary<string, string>();

    public MediaDescriptor Descriptor => new(
        HashSchema.Extensions,
        HashSchema.ContentTypes,
        HashSchema.Metadata,
        Priority: 0,
        IsOptIn: true);

    public async Task<MediaExtractionResult> ExtractAsync(
        MediaItem item,
        IMediaSource source,
        IProgress<MediaProgress>? progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(source);

        var hashes = await HashCalculator.ComputeAsync(source, item.Length, progress, cancellationToken)
            .ConfigureAwait(false);
        progress?.Report(new MediaProgress(1));

        var values = new List<MediaMetadataValue>(3)
        {
            new(HashSchema.Ed2k, MediaMetadataType.Text, Text: hashes.Ed2k),
            new(HashSchema.Tth, MediaMetadataType.Text, Text: hashes.Tth),
            new(HashSchema.Sha256, MediaMetadataType.Text, Text: hashes.Sha256)
        };
        return new MediaExtractionResult(values);
    }
}
