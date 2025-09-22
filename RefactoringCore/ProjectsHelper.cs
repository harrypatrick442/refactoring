using RefactoringCore.FileSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace RefactoringCore
{
    public static class ProjectsHelper
    {
        public static ProjectFile[] FindAllProjectsRecursivelyIgnoringJunk(
            string rootDirectory)
        {
            string[] paths = DirectoryHelper.GetFilesRecursively(
                new DirectoryInfo(rootDirectory))
                .Where(f => !f.FullName.Contains("\\junk\\"))
                .Where(f => !Path.GetFileNameWithoutExtension(f.FullName).Contains(
                    Constants.NEW_PROJECT_SUFFIX))
                .Where(
                f =>
                {
                    return f.Extension == ".csproj";
                }
                ).Select(f => f.FullName).ToArray();
            return paths.Select((p) => ProjectParser.ParseProject(p)).ToArray();
        }
        public static void CheckNoDuplicatesByName(ProjectFile[] projectFiles)
        {
            Dictionary<string, ProjectFile> namesSeenNormalized = new Dictionary<string, ProjectFile>();
            foreach (ProjectFile projectFile in projectFiles)
            {
                if (namesSeenNormalized.TryGetValue(projectFile.NameNormalized, out ProjectFile otherProjectFile))
                {
                    throw new Exception($"Duplicated project file name at path \"{projectFile.Path}\" and \"{otherProjectFile.Path}\"");
                }
                namesSeenNormalized.Add(projectFile.NameNormalized, projectFile);
            }
        }
        public static string NormalizeName(string name)
        {
            return name.ToLowerInvariant();
        }
    }

}