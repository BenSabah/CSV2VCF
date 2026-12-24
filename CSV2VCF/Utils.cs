using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CSV2VCF
{
    public static class Utils
    {
        private static readonly UTF8Encoding s_strictUtf8 = new UTF8Encoding(false, true);

        private static string decodeBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return string.Empty;
            }

            // BOM checks
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            {
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            }

            // Try strict UTF-8 (handles ASCII and UTF-8 without BOM)
            try
            {
                return s_strictUtf8.GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                // Fall back to Windows-1255 for legacy Hebrew ANSI CSVs
                return Encoding.GetEncoding(1255).GetString(bytes);
            }
        }

        private static string[][] parseCsv(string content)
        {
            List<string[]> rows = new List<string[]>();
            if (string.IsNullOrEmpty(content))
            {
                return rows.ToArray();
            }

            List<string> currentRow = new List<string>();
            StringBuilder currentField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char c = content[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '"')
                        {
                            currentField.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        currentField.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        currentRow.Add(currentField.ToString());
                        currentField.Clear();
                    }
                    else if (c == '\r' || c == '\n')
                    {
                        if (c == '\r' && i + 1 < content.Length && content[i + 1] == '\n')
                        {
                            i++;
                        }

                        currentRow.Add(currentField.ToString());
                        currentField.Clear();

                        if (currentRow.Any(f => !string.IsNullOrWhiteSpace(f)))
                        {
                            rows.Add(currentRow.ToArray());
                        }
                        currentRow.Clear();
                    }
                    else
                    {
                        currentField.Append(c);
                    }
                }
            }

            if (currentField.Length > 0 || currentRow.Count > 0)
            {
                currentRow.Add(currentField.ToString());
                if (currentRow.Any(f => !string.IsNullOrWhiteSpace(f)))
                {
                    rows.Add(currentRow.ToArray());
                }
            }

            return rows.ToArray();
        }

        public static bool ReadCsvFileAs2dArray(string i_CsvFilePath, out string[][] fileAsArray)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(i_CsvFilePath);
                string content = decodeBytes(bytes);
                fileAsArray = parseCsv(content);
                return fileAsArray.Length > 0;
            }
            catch (Exception)
            {
                fileAsArray = null;
                return false;
            }
        }

        public static bool searchClipboardFor2dArray(out string[][] data)
        {
            try
            {
                var rawClipboardData = Clipboard.GetDataObject();
                if (rawClipboardData == null)
                {
                    data = null;
                    return false;
                }

                var stream = rawClipboardData.GetData(DataFormats.CommaSeparatedValue) as Stream;
                if (stream == null)
                {
                    data = null;
                    return false;
                }

                byte[] clipboardBytes;
                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    clipboardBytes = ms.ToArray();
                }

                string clipboardParsedData = decodeBytes(clipboardBytes).Trim('\0');
                string[][] parsed = parseCsv(clipboardParsedData);

                if (parsed.Length == 0)
                {
                    data = null;
                    return false;
                }

                data = parsed;
                return true;
            }
            catch (Exception)
            {
                data = null;
                return false;
            }
        }

        public static void writeDataToFile(string path, string FileData)
        {
            File.WriteAllText(path, FileData);
            Trace.WriteLine(path);
        }

        public static string flattenedException(Exception e)
        {
            StringBuilder sb = new StringBuilder();
            Exception innerException = e;
            do
            {
                sb.Append(innerException);
                innerException = innerException.InnerException;
            }
            while (innerException != null);
            return sb.ToString();
        }

        public static void SwapColumns(object[][] table, int idx1, int idx2)
        {
            if (table == null || idx1 < 0 || idx2 < 0 || idx1 == idx2)
            {
                return;
            }

            for (int i = 0; i < table.Length; i++)
            {
                if (table[i] != null && idx1 < table[i].Length && idx2 < table[i].Length)
                {
                    object tmp = table[i][idx1];
                    table[i][idx1] = table[i][idx2];
                    table[i][idx2] = tmp;
                }
            }
        }
    }
}
