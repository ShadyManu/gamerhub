using Domain.Enums;

namespace Application.Commons.Interfaces.Services;

public interface IStorageService
{
    /// <summary>
    /// Upload an image to the storage (Azure Blob storage).
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    /// <param name="fileStream">Stream of the picture.</param>
    /// <param name="container">Container name.</param>
    /// <returns>URL of the uploaded picture.</returns>
    Task<string?> UploadFileAsync(string fileName, Stream fileStream, StorageContainerEnum container);

    /// <summary>
    /// Delete an image from the storage (Azure Blob storage).
    /// </summary>
    /// <param name="fileName">Name of the file to delete.</param>
    /// <param name="container">Container name.</param>
    /// <returns>If the operation succeeded.</returns>
    Task<bool> DeleteImageAsync(string fileName, StorageContainerEnum container);
    
    /// <summary>
    /// Gets all file names of a certain container from storage (Azure Blob storage).
    /// </summary>
    /// <param name="container">Container name.</param>
    /// <returns>All the file names inside that container.</returns>
    Task<List<string>> GetAllFileNamesAsync(StorageContainerEnum container);
}