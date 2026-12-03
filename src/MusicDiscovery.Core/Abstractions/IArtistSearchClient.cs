using MusicDiscovery.Core.Models;

namespace MusicDiscovery.Core.Abstractions;

public interface IArtistSearchClient
{
    Task<IReadOnlyList<ArtistSummary>> SearchByNameAsync(
        string name, CancellationToken ct = default);
}