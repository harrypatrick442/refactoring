using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace RefactoringCore
{
    public static class SolutionParser
    {
        private const string PROJECT_LINE_REGEX_STRING = @"^Project\(\""\{(?<typeGuid>[^}]+)\}\""\) = \""(?<name>[^\""]+)\"", \""(?<path>[^\""]+)\"", \""\{(?<guid>[^}]+)\}\""$";
        private static readonly Regex ProjectLineRegex = new Regex(
            PROJECT_LINE_REGEX_STRING,
            RegexOptions.Compiled
        );
        public static SolutionFile ParseSolution(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            var projectEntries = new List<SolutionProjectEntry>();
            var topLines = new List<string>();
            var bottomLines = new List<string>();
            var inProject = false;
            var currentProjectLines = new List<string>();
            int nLine = 0;
            foreach (var line in lines)
            {
                nLine++;
                if (line.StartsWith("Project("))
                {
                    inProject = true;
                    currentProjectLines.Clear();
                    currentProjectLines.Add(line);
                    continue;
                }
                if (inProject && line.Trim() == "EndProject")
                {
                    currentProjectLines.Add(line);
                    var projectText = string.Join(Environment.NewLine, currentProjectLines);
                    var firstLine = currentProjectLines[0];
                    var match = ProjectLineRegex.Match(firstLine);
                    if (!match.Success)
                    {
                        throw new FormatException($"Malformed Project() entry on line {nLine}");
                    }
                    projectEntries.Add(new SolutionProjectEntry
                    (
                        originalText: projectText,
                        typeGuid: match.Groups["typeGuid"].Value,
                        name: match.Groups["name"].Value,
                        path: match.Groups["path"].Value,
                        guid: match.Groups["guid"].Value
                    ));
                    inProject = false;
                    continue;
                }
                if (inProject)
                {
                    currentProjectLines.Add(line);
                    continue;
                }
                if (projectEntries.Count == 0)
                {
                    topLines.Add(line);
                    continue;
                }
                bottomLines.Add(line);
            }
            string top = string.Join(Environment.NewLine, topLines);
            string bottom = string.Join(Environment.NewLine, bottomLines);
            SolutionFile solution = new SolutionFile(
                path: filePath,
                top: top,
                projectEntries: projectEntries,
                bottom: bottom);
            return solution;
        }
    }

}