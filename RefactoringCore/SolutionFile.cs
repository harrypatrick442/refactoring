using System;
using System.Collections.Generic;
using System.Text;
namespace RefactoringCore
{
    public class SolutionFile
    {
        public string Path { get; private set; }
        public string FileNameWithoutExtension { get => System.IO.Path.GetFileNameWithoutExtension(Path); }
        public string Directory
        {
            get
            {
                return System.IO.Path.GetDirectoryName(Path)!;
            }
        }
        public string Top { get; private set; }
        public string Bottom { get; private set; }
        public IReadOnlyList<SolutionProjectEntry> ProjectEntries { get; private set; }
        public SolutionFile(string path, string top, IReadOnlyList<SolutionProjectEntry> projectEntries, string bottom)
        {
            Path = path;

            Top = top;
            ProjectEntries = projectEntries;
            Bottom = bottom;
        }
        public void WriteTo(string path)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Top);
            foreach (var projectEntry in ProjectEntries)
            {
                sb.AppendLine($"Project(\"{{{projectEntry.TypeGuid}}}\") = \"{projectEntry.Name}\", \"{projectEntry.Path}\", \"{{{projectEntry.Guid}}}\"");
                sb.AppendLine("EndProject");
            }
            sb.AppendLine(Bottom);
            File.WriteAllText(path, sb.ToString());
        }
    }
}