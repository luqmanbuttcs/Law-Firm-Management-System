namespace LawFirm.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for physical file storage operations.
    /// </summary>
    /// <remarks>
    /// OCP: New storage backends (Azure Blob, Amazon S3, network share)
    /// implement this interface without touching <see cref="IDocumentRepository"/>
    /// or any UI code.
    /// </remarks>
    public interface IDocumentStorageService
    {
        /// <summary>
        /// Copies a file from <paramref name="sourcePath"/> into the storage
        /// directory for the given case, handling duplicate file names.
        /// </summary>
        /// <param name="sourcePath">The full path of the source file.</param>
        /// <param name="caseID">The case identifier (used to create a sub-folder).</param>
        /// <returns>The full path where the file was saved; null on failure.</returns>
        string SaveFile(string sourcePath, int caseID);

        /// <summary>
        /// Deletes a file from disk.
        /// </summary>
        /// <param name="filePath">The full path of the file to delete.</param>
        /// <returns><c>true</c> if the file was deleted; otherwise, <c>false</c>.</returns>
        bool DeleteFile(string filePath);

        /// <summary>
        /// Checks whether a file exists at the given path.
        /// </summary>
        /// <param name="filePath">The full path to check.</param>
        /// <returns><c>true</c> if the file exists; otherwise, <c>false</c>.</returns>
        bool FileExists(string filePath);
    }
}
