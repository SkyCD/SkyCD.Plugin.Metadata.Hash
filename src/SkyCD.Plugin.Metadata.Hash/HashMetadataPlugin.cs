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
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Hash Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public string OutputSchemaId => HashSchema.MetadataSchemaId;
    public int OutputSchemaVersion => HashSchema.MetadataSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => HashSchema.MetadataPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => HashSchema.Extensions;
    public IReadOnlyList<string> SupportedContentTypes => HashSchema.ContentTypes;
    public int GatheringPriority => 0;
    public bool IsOptIn => true;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var source = input.Stream;
        var length = properties.TryGetValue("Length", out var value) && value is long known && known >= 0
            ? known
            : source.CanSeek ? source.Length : -1;
        if (length < 0)
            return MetadataGatheringResult.Skip(SourceId);

        var hashes = await HashCalculator.ComputeAsync(source, length, input.Progress, cancellationToken)
            .ConfigureAwait(false);
        input.Progress?.Report(new MediaProgress(1));

        properties[HashSchema.Ed2k] = hashes.Ed2k;
        properties[HashSchema.Tth] = hashes.Tth;
        properties[HashSchema.Sha256] = hashes.Sha256;
        return MetadataGatheringResult.Success(SourceId);
    }
}
