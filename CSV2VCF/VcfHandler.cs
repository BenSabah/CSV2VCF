using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CSV2VCF
{
    public class VcfHandler
    {
        static public bool CreateMergedVcfFile(string i_pathOfSingleFile, VcfObject[] i_VcfObjects)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < i_VcfObjects.Length; i++)
            {
                sb.Append(i_VcfObjects[i].CreateVcfDataString());
            }
            Utils.writeDataToFile(i_pathOfSingleFile, sb.ToString());
            return true;
        }

        static public bool CreateMultipleVcfFiles(string i_pathOfFolderForFiles, VcfObject[] i_VcfObjects)
        {
            Directory.CreateDirectory(i_pathOfFolderForFiles);
            char[] invalidChars = Path.GetInvalidFileNameChars();
            HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < i_VcfObjects.Length; i++)
            {
                VcfObject currentVcfObj = i_VcfObjects[i];
                string rawName = currentVcfObj.GetName().Trim();
                if (string.IsNullOrEmpty(rawName))
                {
                    rawName = "contact_" + (i + 1);
                }

                string baseName = string.Join("_", rawName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
                if (string.IsNullOrEmpty(baseName))
                {
                    baseName = "contact_" + (i + 1);
                }

                string uniqueName = baseName;
                int suffix = 2;
                while (!usedNames.Add(uniqueName))
                {
                    uniqueName = baseName + "_" + suffix;
                    suffix++;
                }

                string path = Path.Combine(i_pathOfFolderForFiles, uniqueName + ".vcf");
                Utils.writeDataToFile(path, currentVcfObj.CreateVcfDataString());
            }
            return true;
        }
    }
}