using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace RefactoringCore.FileSystem
{
    public static class PathHelper
    {
        /// <summary>
        /// Like @"C:\Projects\MyApp", @"C:\Projects\MyApp\Models\User.cs" would be true
        /// And @"C:\Projects\MyApp", @"C:\Projects\MyAppExtra" would be false
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="candidatePath"></param>
        /// <returns></returns>
        public static bool IsSubPath(string basePath, string candidatePath)
        {
            var baseFull = Path.GetFullPath(basePath)
                               .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                               .ToUpperInvariant();

            var candidateFull = Path.GetFullPath(candidatePath)
                                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                                    .ToUpperInvariant();

            return candidateFull.StartsWith(baseFull + Path.DirectorySeparatorChar);
        }
        /*
        public static bool ContainsOrEqualsPath(FileSystemInfo containing, FileSystemInfo beingContained)
        {
            var containingPath = Path.GetFullPath(containing.FullName)
                                     .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                                     .ToUpperInvariant();

            var containedPath = Path.GetFullPath(beingContained.FullName)
                                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                                    .ToUpperInvariant();

            return containedPath == containingPath ||
                   containedPath.StartsWith(containingPath + Path.DirectorySeparatorChar);
        }*/

        public static bool ContainsOrEqualsPath(FileSystemInfo containing, FileSystemInfo beingContained)
        {
            return beingContained.FullName.Contains(containing.FullName);
        }
        public static string GetRelativePath(string fromPath, string toPath)
        {

            // Require trailing backslash for path
            string pathSeperator = "" + Path.DirectorySeparatorChar;
            if (!fromPath.EndsWith(pathSeperator))
                fromPath += pathSeperator;

            Uri baseUri = new Uri(fromPath);
            Uri fullUri = new Uri(toPath);

            Uri relativeUri = baseUri.MakeRelativeUri(fullUri);

            // Uri's use forward slashes so convert back to backward slashes
            return relativeUri.ToString().Replace("%20", " ").Replace("/", pathSeperator);
        }
        public static string GetLastFolderName(string folderPath)
        {
            string[] splits = folderPath.Split(Path.DirectorySeparatorChar);
            return splits[splits.Length - 1];
        }
        public static bool EqualPaths(string pathA, string pathB)
        {
            return NormalizePath(pathA) == NormalizePath(pathB);
        }
        public static string NormalizePath(string path)
        {
            if (path == null)
                return null;
            return Path.GetFullPath(new Uri(path).LocalPath)
                       .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).ToLowerInvariant();
            //Please do not remove the to lower invariant. If this normalization fails the consequences could be very bad. It's needed
            //If a normalized path is being used somewhere where its printed to the console and looks ugly let me know ill fix it 
            //without breaking the normalization for comparison of paths.
        }
        public static string[] NormalizePaths(IEnumerable<string> paths)
        {
            return paths.Select(path => NormalizePath(path)).ToArray();
        }
        public static string GetPathMe()
        {
            return Assembly.GetEntryAssembly().Location;
        }
        public static string ForwardSlash(string path)
        {
            return path?.Replace("\\", "/");
        }
    }
}
