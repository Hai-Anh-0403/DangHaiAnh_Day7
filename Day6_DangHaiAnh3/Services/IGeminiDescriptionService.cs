namespace Day6_DuongVietNam2.Services;

public interface IGeminiDescriptionService
{
    Task<string> GenerateDescriptionAsync(string title, string genre, string releaseYear, CancellationToken cancellationToken);
}
