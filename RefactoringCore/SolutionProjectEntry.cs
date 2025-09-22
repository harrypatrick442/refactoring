
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.IO.Compression;
namespace RefactoringCore
{
    public class SolutionProjectEntry
    {
        public string OriginalText { get; private set; }
        public string TypeGuid { get; private set; }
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
        private string _Path;
        public string Path
        {
            get
            {
                return _Path;
            }
            set
            {
                _Path = value;
            }
        }
        public string Guid { get; private set; }
        public SolutionProjectEntry(
            string originalText,
            string typeGuid, string name, string path, string guid)
        {
            OriginalText = originalText;
            TypeGuid = typeGuid;
            Name = name;
            _Path = path;
            Guid = guid;
        }
    }
}