using System.IO;
using System.Threading.Tasks;

namespace MottuChallenge.Domain.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType);
        Task<bool> DeleteFileAsync(string filePath);
        Task<Stream> DownloadFileAsync(string filePath);
        Task<bool> FileExistsAsync(string filePath);
    }
}

