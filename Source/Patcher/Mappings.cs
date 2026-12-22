using S6Patcher.Source.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace S6Patcher.Source.Patcher
{
    public class Mappings(execID _ID, BinaryParser _Parser)
    {
        public static readonly Dictionary<string, string> UIFeatures = new()
        {
            {"cbHighTextures",      "HTS"},
            {"cbScalingPlacing",    "SCP"},
            {"cbEntityLimits",      "ENL"},
            {"cbMapBorder",         "BMB"},
            {"cbDevMode",           "DVM"},
            {"cbAllEntities",       "AET"},
            {"cbScriptBugFixes",    "SBF"},
            {"cbLimitedEdition",    "LME"},
            {"cbResolution",        "RES"},
            {"cbCursorFixes",       "CUR"},
            {"cbRelocFix",          "ASL"},
        };

        public Dictionary<uint, byte[]> GetMapping(List<string> Features)
        {
            Dictionary<uint, byte[]> Mapping = [];
            foreach (string Feature in Features)
            {
                Mapping = Mapping.Union(_Parser.ParseBinaryWrapper(_ID, Feature)).ToDictionary(K => K.Key, V => V.Value);
            }

            return Mapping;
        }

        public Dictionary<uint, byte[]> GetVersionMapping(string Version)
        {
            Dictionary<uint, byte[]> Mapping = _Parser.ParseBinaryWrapper(_ID, "VER");
            byte[] VersionBytes = Encoding.ASCII.GetBytes(Version + "\0");
            byte[] Placeholder = [0xCC, 0xCC, 0xCC, 0xCC];
            KeyValuePair<uint, byte[]> VersionEntry = Mapping.FirstOrDefault(Element => Element.Value.SequenceEqual(Placeholder));
            Mapping[VersionEntry.Key] = VersionBytes;
            return Mapping;
        }
        
        public Dictionary<uint, byte[]> GetAutoSaveMapping(double Time)
        {
            Dictionary<uint, byte[]> Mapping = _Parser.ParseBinaryWrapper(_ID, "ATS");
            UpdateMappingValueAtIndex(Mapping, 0x00, Time == 0.0 ? [0xEB] : [0x76]);
            UpdateMappingValueAtIndex(Mapping, 0x01, BitConverter.GetBytes(Time * 60000));

            return Mapping;
        }

        public Dictionary<uint, byte[]> GetZoomLevelMapping(double ZoomLevel, float ClutterFarDistance)
        {
            byte[] Level = _ID == execID.OV ? BitConverter.GetBytes(ZoomLevel) : BitConverter.GetBytes(ClutterFarDistance);
            Dictionary<uint, byte[]> Mapping = _Parser.ParseBinaryWrapper(_ID, "ZLM");
            UpdateMappingValueAtIndex(Mapping, 0x00, Level);
            UpdateMappingValueAtIndex(Mapping, 0x01, BitConverter.GetBytes(ClutterFarDistance + 4800f));

            return Mapping;
        }

        public Dictionary<uint, byte[]> GetDocumentsFolderMapping(string FolderPath)
        {
            Dictionary<uint, byte[]> Mapping = _Parser.ParseBinaryWrapper(_ID, "DCP");
            byte[] UnicodePath = Encoding.Unicode.GetBytes(FolderPath + "\0");
            UpdateMappingValueAtIndex(Mapping, 0xCC, UnicodePath);

            return Mapping;
        }

        public Dictionary<uint, byte[]> GetScriptFileMapping() => _Parser.ParseBinaryWrapper(_ID, "SFM");
        public Dictionary<uint, byte[]> GetEasyDebugMapping() => _Parser.ParseBinaryWrapper(_ID, "EDG");
        public Dictionary<uint, byte[]> GetModloaderMapping() => _Parser.ParseBinaryWrapper(_ID, "MDL");

        private static void UpdateMappingValueAtIndex(Dictionary<uint, byte[]> Mapping, byte Value, byte[] Replacement)
        {
            uint Key = Mapping.FirstOrDefault(Element => Element.Value[0] == Value).Key;
            Mapping[Key] = Replacement;
        }
    }
}
