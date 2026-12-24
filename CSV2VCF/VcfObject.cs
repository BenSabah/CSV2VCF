using System;
using System.Collections.Generic;

namespace CSV2VCF
{
    public class VcfObject
    {
        static string Vcf_Format = @"" +
         "BEGIN:VCARD\r\n" +
         "VERSION:3.0\r\n" +
         "N:{0}\r\n" +
         "FN:{0}\r\n" +
         "TEL;TYPE=cell,voice:{1}\r\n" +
         "END:VCARD\r\n";

        private static string escapeVcfText(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value
                .Replace("\\", "\\\\")
                .Replace(";", "\\;")
                .Replace(",", "\\,")
                .Replace("\r\n", "\\n")
                .Replace("\n", "\\n")
                .Replace("\r", "\\n");
        }

        private static string sanitizePhone(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value
                .Replace("\r", string.Empty)
                .Replace("\n", string.Empty)
                .Trim();
        }

        public enum VcfProperties
        {
            e_title,
            e_Name,
            e_Number
        }

        Dictionary<VcfProperties, string> vcfData;

        public VcfObject(Dictionary<VcfProperties, string> i_vcfData)
        {
            vcfData = i_vcfData != null
                ? new Dictionary<VcfProperties, string>(i_vcfData)
                : new Dictionary<VcfProperties, string>();
        }

        public VcfObject(string name, string number)
        {
            vcfData = new Dictionary<VcfProperties, string>();
            SetValue(VcfProperties.e_Name, name ?? string.Empty);
            SetValue(VcfProperties.e_Number, number ?? string.Empty);
        }

        public void SetValue(VcfProperties prop, string value)
        {
            vcfData[prop] = value ?? string.Empty;
        }

        public bool TryGetValue(VcfProperties prop, out string value)
        {
            return vcfData.TryGetValue(prop, out value);
        }

        public string GetName()
        {
            TryGetValue(VcfProperties.e_Name, out string name);
            return name ?? string.Empty;
        }

        public string GetNumber()
        {
            TryGetValue(VcfProperties.e_Number, out string number);
            return number ?? string.Empty;
        }

        public string CreateVcfDataString()
        {
            return string.Format(Vcf_Format, escapeVcfText(GetName()), sanitizePhone(GetNumber()));
        }

        public override string ToString()
        {
            return GetName() + " > " + GetNumber();
        }
    }
}
