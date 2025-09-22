
using System.Xml.Linq;

namespace RefactoringCore
{
    public class ProjectInclude
    {
        private XElement _XElement;
        private string _RelativePath;
        public string RelativePath
        {
            get
            {
                return _RelativePath;
            }
            set
            {
                _RelativePath = value;
                _XElement.Attribute("Include")!.Value = _RelativePath;
            }
        }
        public string FileName { get; private set; }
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
        public ProjectInclude(string relativePath, XElement xElement)
        {
            _RelativePath = relativePath;
            _XElement = xElement;
            FileName = Path.GetFileName(relativePath);
            Name = Path.GetFileNameWithoutExtension(RelativePath);
        }
    }
}
