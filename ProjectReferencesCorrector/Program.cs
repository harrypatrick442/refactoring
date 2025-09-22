using RefactoringCore;
class Program
{
    private const string ROOT_DIRECTORY_FOR_ALL_POSSIBLE_INCLUDES = "C:\\repos\\";
    public static void Main(string[] args)
    {
        try
        {
            ProjectFile[] allProjectFiles = ProjectsHelper.FindAllProjectsRecursivelyIgnoringJunk(ROOT_DIRECTORY_FOR_ALL_POSSIBLE_INCLUDES);
            ProjectsHelper.CheckNoDuplicatesByName(allProjectFiles);
            Dictionary<string, ProjectFile> mapProjectNameNormalizedToProjectFile = allProjectFiles
                .ToDictionary(p => p.NameNormalized, p => p);
            foreach (ProjectFile projectFile in allProjectFiles)
            {
                foreach (ProjectInclude projectInclude in projectFile.Includes) {
                    if (mapProjectNameNormalizedToProjectFile.TryGetValue(
                        projectInclude.NameNormalized, out ProjectFile dependencyProjectFile))
                    {
                        string newRelativePath = ResolveRelativeProjectPathForProject(projectFile, dependencyProjectFile);
                        projectInclude.RelativePath = newRelativePath;
                    }
                }
                projectFile.WriteToFile();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }
    private static string ResolveRelativeProjectPathForProject(
        ProjectFile projectFileIncluding, ProjectFile projectFileBeingIncluded)
    {

        return Path.GetRelativePath(projectFileIncluding.Directory, projectFileBeingIncluded.Path);
    }
}