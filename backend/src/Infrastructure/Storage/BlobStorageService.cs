using System.Diagnostics;
using Application.Commons.Interfaces.Services;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Domain.Enums;
using ImageMagick;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Storage;

public class BlobStorageService : IStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly ILogger<BlobStorageService> _logger;
    
    private const string UserContainerName = "users";
    private const string SessionContainerName = "sessions";
    private static readonly string[] NonStandardFormats =
    [
        ".heic", 
        ".heif", 
        ".tiff", 
        ".tif", 
        ".raw", 
        ".arw",  // Sony
        ".cr2",  // Canon
        ".nef",  // Nikon
        ".orf",  // Olympus
        ".rw2"   // Panasonic
    ];
    
    public BlobStorageService(IConfiguration configuration, ILogger<BlobStorageService> logger)
    {
        _logger = logger;
        var connectionString = configuration.GetConnectionString("Storage");
        _blobServiceClient = new BlobServiceClient(connectionString);
    }
    
    public async Task<string?> UploadFileAsync(string fileName, Stream fileStream, StorageContainerEnum container)
    {
        var containerName = container switch
        {
            StorageContainerEnum.User => UserContainerName,
            StorageContainerEnum.Session => SessionContainerName,
            _ => throw new UnreachableException()
        };
        
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var needsConversion = container is StorageContainerEnum.Session or StorageContainerEnum.User && IsNonStandardFormat(extension);
        
        var uploadStream = fileStream;
        var newFileName = fileName;
        
        if (needsConversion)
        {
            try
            {
                // Create a copy of the original stream for conversion
                var memoryStream = new MemoryStream();
                fileStream.Position = 0;
                await fileStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                
                // Convert the image to JPEG using ImageMagick
                using var image = new MagickImage(memoryStream);
                var convertedStream = new MemoryStream();
                
                // Set JPEG quality (0-100)
                image.Quality = 85;
                await image.WriteAsync(convertedStream, MagickFormat.Jpeg);
                convertedStream.Position = 0;
                    
                // Use the new stream for upload
                uploadStream = convertedStream;
                    
                // Update the file name with the correct extension
                newFileName = Path.GetFileNameWithoutExtension(fileName) + ".jpg";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while converting image {FileName} to JPEG", fileName);
                // Bring the stream back to the initial position
                fileStream.Position = 0;
                return null;
            }
        }
        
        // Execute the file upload
        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var blobClient = containerClient.GetBlobClient(newFileName);
        
        await blobClient.UploadAsync(uploadStream, overwrite: true);
        
        // If we created a new stream during conversion, dispose of it
        if (needsConversion && uploadStream != fileStream)
        {
            await uploadStream.DisposeAsync();
        }
        
        return blobClient.Uri.ToString();
    }
    
    public async Task<bool> DeleteImageAsync(string fileName, StorageContainerEnum container)
    {
        var containerName = container switch
        {
            StorageContainerEnum.User => UserContainerName,
            StorageContainerEnum.Session => SessionContainerName,
            _ => throw new UnreachableException()
        };
        
        try
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(fileName);
        
            var response = await blobClient.DeleteIfExistsAsync();
            return response.Value; // Gives back true if the blob was deleted, false if it didn't exist
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting image {FileName} from container {Container}", fileName, container);
            return false;
        }
    }

    public async Task<List<string>> GetAllFileNamesAsync(StorageContainerEnum container)
    {
        var containerName = container switch
        {
            StorageContainerEnum.User => UserContainerName,
            StorageContainerEnum.Session => SessionContainerName,
            _ => throw new UnreachableException()
        };

        var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
        var fileNames = new List<string>();

        await foreach (var blobItem in containerClient.GetBlobsAsync())
        {
            fileNames.Add(blobItem.Name);
        }

        return fileNames;
    }
    
    private static bool IsNonStandardFormat(string extension) =>
        Array.Exists(NonStandardFormats, ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase));
}