using Microsoft.Win32.SafeHandles;
using S6Patcher.Properties;
using S6Patcher.Source.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace S6Patcher.Source.Patcher
{
    public sealed class UserScriptHandler
    {
        // <Documents>/THE SETTLERS - Rise of an Empire/Script/UserScriptGlobal.lua && UserScriptLocal.lua are ...
        // always loaded by the game when a map is started!
        private UserScriptHandler() {}
        public static UserScriptHandler Instance {get;} = new();

        private readonly Dictionary<string, byte[]> Scripts = new()
        {
            {"UserScriptLocal.lua", Resources.UserScriptLocal},
            {"EMXBinData.s6patcher", Resources.EMXBinData},
            {"UserScriptGlobal.lua", Resources.UserScriptGlobal}
        };

        public string GlobalDocuments {get; set;} = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        public bool DoesUserScriptDirectoryExist() => GetUserScriptDirectories().Count != 0;
        public List<string> GetUserScriptDirectories() => !string.IsNullOrEmpty(GlobalDocuments) ? SelectUserScriptDirectories(GlobalDocuments) : [];
        private static List<string> SelectUserScriptDirectories(string Documents) => [.. Directory.GetDirectories(Documents)
                .Where(Element => Element.Contains("Aufstieg eines") || Element.Contains("Rise of an"))
                .Select(Element => {Element = Path.Combine(Documents, Element); return Element;})];

        public void WriteUserScriptFiles()
        {
            Parallel.ForEach(GetUserScriptDirectories(), Entry =>
            {
                string CurrentPath = Path.Combine(Entry, "Script");
                try
                {
                    Directory.CreateDirectory(CurrentPath);
                    Parallel.ForEach(Scripts, Element =>
                    {
                        string FilePath = Path.Combine(CurrentPath, Element.Key);
                        SafeFileHandle Handle = File.OpenHandle(FilePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
                        try
                        {
                            RandomAccess.Write(Handle, Element.Value, 0x0);
                            RandomAccess.SetLength(Handle, Element.Value.Length);
                        }
                        catch (Exception ex)
                        {
                            Logger.Instance.Log(ex.ToString());
                            ErrorTracking.Increment();
                            return;
                        }
                        finally
                        {
                            if (!Handle.IsClosed)
                            {
                                Handle.Dispose();
                            }
                        }

                        Logger.Instance.Log("Wrote ScriptFile named " + Element.Key + " to " + CurrentPath);
                    });
                }
                catch (Exception ex)
                {
                    Logger.Instance.Log(ex.ToString());
                    ErrorTracking.Increment();
                    return;
                }
            });
        }
    }
}
