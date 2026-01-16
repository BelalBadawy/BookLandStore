using Microsoft.AspNetCore.Http;

namespace BookLand.Application.Interfaces.Common.Common
{
    public interface IFileStorageService
    {
        /// <summary>
        /// Saves a file to the specified folder within the web root.
        /// </summary>
        /// <param name="file">The file to save.</param>
        /// <param name="folderName">The target folder name (e.g., "images/banners").</param>
        /// <returns>The generated filename.</returns>
        Task<string> SaveFileAsync(IFormFile file, string folderName);

        /// <summary>
        /// Deletes a file from the specified folder within the web root.
        /// </summary>
        /// <param name="fileName">The filename to delete.</param>
        /// <param name="folderName">The folder name where the file is located.</param>
        void DeleteFile(string fileName, string folderName);
    }
}
