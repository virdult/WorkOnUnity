using System;
using System.IO;
using UnityEngine;

namespace Project.Core
{
    public sealed class BankSaveStore
    {
        public string SavePath { get; }

        public BankSaveStore(string fileName = "resource_bank.json")
        {
            SavePath = Path.Combine(Application.persistentDataPath, fileName);
        }

        public BankSaveData Load()
        {
            if (!File.Exists(SavePath))
            {
                return new BankSaveData();
            }

            try
            {
                string json = File.ReadAllText(SavePath);
                BankSaveData data = JsonUtility.FromJson<BankSaveData>(json);
                return data ?? new BankSaveData();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to load bank save at '{SavePath}': {ex.Message}");
                return new BankSaveData();
            }
        }

        public void Save(BankSaveData data)
        {
            string tempPath = SavePath + ".tmp";

            try
            {
                string directory = Path.GetDirectoryName(SavePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(tempPath, json);

                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }

                File.Move(tempPath, SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save bank at '{SavePath}': {ex.Message}");
            }
        }
    }
}