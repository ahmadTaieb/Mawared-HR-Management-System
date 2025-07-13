namespace Mawared.Helpers.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folderPath);
        Task DeleteFileAsync(string filePath);
        Task<string> UpdateFileAsync(IFormFile newFile, string oldFilePath, string folderPath);
    }
}
