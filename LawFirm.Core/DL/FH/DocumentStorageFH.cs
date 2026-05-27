using System;
using System.IO;
using LawFirm.Core.Interfaces;

namespace LawFirm.Core.DL.FH
{
    /// <summary>
    /// Local file system implementation of <see cref="IDocumentStorageService"/>.
    /// Stores documents under: {BaseDirectory}\Documents\{CaseID}\
    /// </summary>
    /// <remarks>
    /// OCP: To switch to Azure Blob or S3, create a new class implementing
    /// <see cref="IDocumentStorageService"/> and update ObjectHandler — no other
    /// code changes needed.
    /// </remarks>
    public class DocumentStorageFH : IDocumentStorageService
    {
        /// <summary>Root storage folder.</summary>
        private readonly string rootPath;

        /// <summary>
        /// Initializes with the default storage root:
        /// {AppDomain.CurrentDomain.BaseDirectory}\Documents\
        /// </summary>
        public DocumentStorageFH()
        {
            rootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
        }

        /// <summary>
        /// Copies a file to the case-specific folder.
        /// Handles duplicate names by appending _1, _2, etc.
        /// </summary>
        public string SaveFile(string sourcePath, int caseID)
        {
            try
            {
                if (!File.Exists(sourcePath))
                    return null;

                // Create case sub-directory
                string caseFolder = Path.Combine(rootPath, caseID.ToString());
                if (!Directory.Exists(caseFolder))
                    Directory.CreateDirectory(caseFolder);

                // Resolve file name and handle duplicates
                string originalName = Path.GetFileNameWithoutExtension(sourcePath);
                string extension = Path.GetExtension(sourcePath);
                string destinationName = originalName + extension;
                string destinationPath = Path.Combine(caseFolder, destinationName);

                int counter = 1;
                while (File.Exists(destinationPath))
                {
                    destinationName = $"{originalName}_{counter}{extension}";
                    destinationPath = Path.Combine(caseFolder, destinationName);
                    counter++;
                }

                File.Copy(sourcePath, destinationPath);
                return destinationPath;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Deletes a file from disk.
        /// </summary>
        public bool DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks whether a file exists on disk.
        /// </summary>
        public bool FileExists(string filePath)
        {
            return File.Exists(filePath);
        }
    }
}
