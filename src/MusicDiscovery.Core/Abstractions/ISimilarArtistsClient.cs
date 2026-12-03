using MusicDiscovery.Core.Models;

namespace MusicDiscovery.Core.Abstractions;

public interface ISimilarArtistsClient
{
    Task<IReadOnlyList<SimilarArtist>> GetSimilarAsync(
        Guid artistMbid, CancellationToken ct = default);
}