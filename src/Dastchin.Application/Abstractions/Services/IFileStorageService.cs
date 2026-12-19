namespace Dastchin.Application.Abstractions.Services;

/// <summary>
/// Defines file storage operations.
/// </summary>
public interface IFileStorageService
{
    Task<string> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}