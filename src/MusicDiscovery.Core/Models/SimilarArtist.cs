
namespace MusicDiscovery.Core.Models;

public sealed record SimilarArtist(
    Guid Mbid,
    string Name,
    int Score);