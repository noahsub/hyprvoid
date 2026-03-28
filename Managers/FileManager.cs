////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// FileManager.cs
// Manages file operations.
//
// Copyright (C) 2026 noahsub <https://github.com/noahsub>
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System.IO;

namespace hyprvoid.Managers;

public static class FileManager
{
    // Lock file to check for multiple instances of program UI running
    private static FileStream? _lockFile;
    
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// METADATA
    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    public static long GetFileSize(string filePath)
    {
        if (File.Exists(filePath))
        {
            var fileInfo = new FileInfo(filePath);
            return fileInfo.Length;
        }

        return -1;
    }

    public static bool FileLocked(string filePath)
    {
        // If the lock file is not already locked, lock it and return false
        try
        {
            _lockFile = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            _lockFile.Lock(0, 0);
            return false;
        }
        // otherwise return true
        catch
        {
            return true;
        }
    }
}
