using System.Xml.Linq;

namespace RefactoringCore
{
    public class ProjectFile
    {
        private XDocument _XDocument;
        public string Path { get; private set; }
        public string Directory => System.IO.Path.GetDirectoryName(Path)!;
        public string FileName { get => System.IO.Path.GetFileName(Path); }
        public string Name { get; private set; }
        private string? _NameNormalized;
        public string NameNormalized
        {
            get
            {
                if (_NameNormalized == null)
                {
                    _NameNormalized = ProjectsHelper.NormalizeName(Name);
                }
                return _NameNormalized;
            }
        }
        public string FullContent { get; private set; }
        public ProjectInclude[] Includes { get; private set; }
        public ProjectFile(string path, XDocument xDocument, string name, string fullContent, ProjectInclude[] includes)
        {
            _XDocument = xDocument;
            Path = path;
            Name = name;
            FullContent = fullContent;
            Includes = includes;
        }
        public void WriteToFile()
        {
            _XDocument.Save(Path);
        }
        public void WriteToFile(string path)
        {
            _XDocument.Save(path);
        }
    }
}