using MusicDiscovery.Core.Models;

namespace MusicDiscovery.Core.Services;

public interface ISimilarMusicService
{
    Task<IReadOnlyList<ArtistSummary>> SearchArtistsAsync(
        string name, CancellationToken ct = default);

    Task<IReadOnlyList<SimilarArtist>> GetSimilarArtistsAsync(
        Guid artistMbid, CancellationToken ct = default);
}