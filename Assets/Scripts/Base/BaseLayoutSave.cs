using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace VoxelMilitaryRPG.Base
{
    [Serializable]
    public sealed class BaseLayoutSave
    {
        public List<BaseBuildingData> buildings = new List<BaseBuildingData>();
    }

    public static class BaseLayoutStore
    {
        private const string FileName = "base-layout.json";
        private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        public static void Save(IEnumerable<BaseBuildingData> buildings)
        {
            var data = new BaseLayoutSave();
            data.buildings.AddRange(buildings);
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }

        public static BaseLayoutSave Load()
        {
            if (!File.Exists(SavePath)) return new BaseLayoutSave();
            try
            {
                return JsonUtility.FromJson<BaseLayoutSave>(File.ReadAllText(SavePath)) ?? new BaseLayoutSave();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not read base layout: {exception.Message}");
                return new BaseLayoutSave();
            }
        }
    }
}