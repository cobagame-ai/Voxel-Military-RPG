using System;
using UnityEngine;

namespace VoxelMilitaryRPG.Base
{
    [Serializable]
    public sealed class BaseBuildingData
    {
        public string id;
        public string buildingType;
        public Vector3 position;
        public float yaw;

        public BaseBuildingData(string id, string buildingType, Vector3 position, float yaw)
        {
            this.id = id;
            this.buildingType = buildingType;
            this.position = position;
            this.yaw = yaw;
        }
    }
}