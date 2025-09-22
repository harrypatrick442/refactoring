
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.IO.Compression;
using RefactoringCore;
class Program
{
    private const string SOLUTION_FILE_PATH = "C:\\repos\\echat\\EChat.sln",
        ROOT_DIRECTORY_FOR_ALL_POSSIBLE_INCLUDES = "C:\\repos\\";
    public static void Main(string[] args)
    {
        try
        {
            SolutionFile solutionFile = SolutionParser.ParseSolution(SOLUTION_FILE_PATH);
            ProjectFile[] allProjectFiles = ProjectsHelper.FindAllProjectsRecursivelyIgnoringJunk(ROOT_DIRECTORY_FOR_ALL_POSSIBLE_INCLUDES);
            ProjectsHelper.CheckNoDuplicatesByName(allProjectFiles);
            Dictionary<string, ProjectFile> mapProjectNameNormalizedToProjectFile = allProjectFiles
                .ToDictionary(p=>p.NameNormalized, p=>p);
            foreach (SolutionProjectEntry projectEntry in solutionFile.ProjectEntries) { 
                if(!mapProjectNameNormalizedToProjectFile.TryGetValue(
                    projectEntry.NameNormalized, out ProjectFile projectFile)){
                    throw new Exception($"Had no {nameof(ProjectFile)} for {projectEntry.Name}");
                }
                string newPath = ResolveRelativeProjectPathForSolution(solutionFile, projectFile.Path);
                projectEntry.Path = newPath;
            }
            string newSlnPath = Path.Combine(solutionFile.Directory,
                $"{solutionFile.FileNameWithoutExtension}{Constants.NEW_PROJECT_SUFFIX}.sln");
            solutionFile.WriteTo(newSlnPath);
        }
        catch (Exception ex)
        {

            Console.WriteLine(ex);
        }
    }
    private static string ResolveRelativeProjectPathForSolution(
        SolutionFile solutionFile, string projectPath)
    {

        return Path.GetRelativePath(solutionFile.Directory, projectPath);
    }
}