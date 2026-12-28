using System.IO;
using UnityEngine;

namespace ElonLifeSim.Unity.Bootstrap
{
    /// <summary>Writes the Core save string under persistent data.</summary>
    public static class SaveStore
    {
        public static string FilePath =>
            Path.Combine(Application.persistentDataPath, "elon_life_save.txt");

        public static bool Exists()
        {
            return File.Exists(FilePath);
        }

        public static bool Write(string text)
        {
            try
            {
                File.WriteAllText(FilePath, text ?? string.Empty);
                return true;
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[ElonLifeSim] Save failed: " + ex.Message);
                return false;
            }
        }

        public static bool TryRead(out string text)
        {
            text = null;
            try
            {
                if (!File.Exists(FilePath))
                    return false;
                text = File.ReadAllText(FilePath);
                return !string.IsNullOrEmpty(text);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[ElonLifeSim] Load failed: " + ex.Message);
                return false;
            }
        }
    }
}
