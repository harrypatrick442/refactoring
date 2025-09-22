
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.IO.Compression;
using RefactoringCore;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using System.Xml.Linq;
using System.Security.Cryptography.Xml;
class Program
{
    private const string ROOT_DIRECTORY_FOR_ALL_POSSIBLE_INCLUDES = "C:\\repos\\";
    public static void Main(string[] args)
    {
        try
        {
            ProjectFile[] allProjectFiles = ProjectsHelper.FindAllProjectsRecursivelyIgnoringJunk(ROOT_DIRECTORY_FOR_ALL_POSSIBLE_INCLUDES);
            ProjectsHelper.CheckNoDuplicatesByName(allProjectFiles);
            
            foreach (ProjectFile projectFile in allProjectFiles)
            {
                Console.WriteLine($"Cleaning up project \"{projectFile.Name}\". ");
                string[] unusedProjectPaths = GetUnusedProjectPaths(projectFile);
                if (!unusedProjectPaths.Any())
                {
                    Console.WriteLine($"Found no unused project references");
                    continue;
                }
                Console.WriteLine($"Found unused project references");
                HashSet<string> unusedProjectNames = unusedProjectPaths
                    .Select(u => Path.GetFileName(u))
                    .ToHashSet();
                RemoveUnusedProjectReferences(projectFile.Path, unusedProjectNames);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        
    }
    private static string[] GetUnusedProjectPaths(ProjectFile projectFile)
    {
        //MSBuildLocator.RegisterDefaults();
        using (var workspace = MSBuildWorkspace.Create())
        {
            var taskOpenProject = workspace.OpenProjectAsync(projectFile.Path);
            taskOpenProject.Wait();
            Project project = taskOpenProject.Result!;
            var taskGetCompilation = project.GetCompilationAsync();
            taskGetCompilation.Wait();
            Compilation compilation = taskGetCompilation.Result!;
            HashSet<string> projectFileNamesDirectlyReferenced = 
                projectFile.Includes.Select(p => p.FileName).ToHashSet();
            Project[] referencedProjects = project.ProjectReferences
                .Select(pr => workspace.CurrentSolution.GetProject(pr.ProjectId)!).ToArray();
            referencedProjects = referencedProjects
                .Where(r => projectFileNamesDirectlyReferenced.Contains(Path.GetFileName(r.FilePath)))
                .ToArray();
            return referencedProjects
                .Where(p => !ProjectReferenceIsUsed(
                    project,
                    compilation,
                    p)).Select(p => p.FilePath!).ToArray();
        }
    }
    private static bool ProjectReferenceIsUsed(
        Project thisProject, Compilation compilation, Project dependencyProject) {

        var dependencyAssemblyName = dependencyProject.AssemblyName!;

        foreach (var tree in thisProject.DocumentIds.Select(id => thisProject.GetDocument(id)!.GetSyntaxTreeAsync().Result))
        {
            var semanticModel = compilation.GetSemanticModel(tree!);
            var root = tree!.GetRoot();

            // Inspect all identifiers in the source tree
            var identifiers = root.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.IdentifierNameSyntax>();

            foreach (var id in identifiers)
            {
                var symbol = semanticModel.GetSymbolInfo(id).Symbol;
                if (symbol?.ContainingAssembly?.Name == dependencyAssemblyName)
                {
                    return true;
                }
            }
        }
        return false;
    }
    private static void RemoveUnusedProjectReferences(string projectFilePath, HashSet<string> projectNames)
    {
        var doc = XDocument.Load(projectFilePath);

        // Find all ProjectReference nodes
        var projectRefs = doc.Descendants("ProjectReference")
                             .Where(pr => projectNames.Contains(Path.GetFileName(pr.Attribute("Include")?.Value!)))
                             .ToList();

        foreach (var pr in projectRefs)
        {
            pr.Remove();
        }

        doc.Save(projectFilePath);
    }
}