using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace RefactoringCore
{
    public static class ProjectParser
    {
        public static ProjectFile ParseProject(string filePath)
        {

            string fullContent = File.ReadAllText(filePath);
            // Parse the XML
            var xml = XDocument.Parse(fullContent);
            XElement projectElement;
            if (xml.Elements().Count() != 1 || (projectElement = xml.Elements().First()).Name.LocalName != "Project")
            {
                throw new Exception($"Invalid project file or misunderstood syntax: \"{filePath}\"");
            }
            var projectIncludes = new List<ProjectInclude>();
            foreach (var childElement in projectElement.Elements())
            {
                if (childElement.Name.LocalName != "ItemGroup")
                {
                    continue;
                }
                foreach (var itemGroupChildElement in childElement.Elements())
                {
                    if (itemGroupChildElement.Name.LocalName != "ProjectReference")
                    {
                        continue;
                    }
                    string? relativePath = itemGroupChildElement.Attribute("Include")?.Value;
                    if (relativePath == null)
                    {
                        continue;
                    }
                    projectIncludes.Add(
                        new ProjectInclude(
                            relativePath,
                            itemGroupChildElement
                            )
                        );
                }
            }

            return new ProjectFile(
                path: filePath,
                xml,
                name: Path.GetFileNameWithoutExtension(filePath),
                fullContent: fullContent,
                includes: projectIncludes.ToArray()
            ); ;
        }
    }

}