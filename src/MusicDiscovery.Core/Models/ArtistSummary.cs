
namespace MusicDiscovery.Core.Models;

public sealed record ArtistSummary(
    Guid Mbid,
    string Name,
    string? Disambiguation);