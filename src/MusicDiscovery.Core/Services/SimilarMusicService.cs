using MusicDiscovery.Core.Abstractions;
using MusicDiscovery.Core.Models;

namespace MusicDiscovery.Core.Services;

public sealed class SimilarMusicService(
    IArtistSearchClient search,
    ISimilarArtistsClient similar) : ISimilarMusicService
{
    public Task<IReadOnlyList<ArtistSummary>> SearchArtistsAsync(
        string name, CancellationToken ct = default) =>
        string.IsNullOrWhiteSpace(name)
            ? Task.FromResult<IReadOnlyList<ArtistSummary>>([])
            : search.SearchByNameAsync(name.Trim(), ct);

    public Task<IReadOnlyList<SimilarArtist>> GetSimilarArtistsAsync(
        Guid artistMbid, CancellationToken ct = default) =>
        similar.GetSimilarAsync(artistMbid, ct);
}