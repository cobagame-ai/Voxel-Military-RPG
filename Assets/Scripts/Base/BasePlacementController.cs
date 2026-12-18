using System.Collections.Generic;
using UnityEngine;

namespace VoxelMilitaryRPG.Base
{
    public sealed class BasePlacementController : MonoBehaviour
    {
        [SerializeField] private Camera overviewCamera;
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private float placementHeight;
        [SerializeField] private bool snapToGrid;
        [SerializeField, Min(0.25f)] private float gridSize = 1f;
        [SerializeField] private float placementRadius = 45f;
        [SerializeField] private Transform buildingRoot;

        private Transform selected;
        private float selectedYaw;
        private readonly List<BaseBuildingData> savedBuildings = new List<BaseBuildingData>();

        private void Awake()
        {
            if (overviewCamera == null) overviewCamera = Camera.main;
            if (buildingRoot == null) buildingRoot = transform;
        }

        private void Update()
        {
            if (overviewCamera == null) return;
            if (Input.GetMouseButtonDown(0)) TrySelectOrBeginMove();
            if (selected != null && Input.GetMouseButton(0)) MoveSelected();
            if (selected != null && Input.GetKeyDown(KeyCode.R)) RotateSelected(90f);
            if (Input.GetMouseButtonUp(0)) FinishMove();
        }

        public void SelectBuilding(Transform building)
        {
            if (building == null || !building.IsChildOf(buildingRoot)) return;
            selected = building;
            selectedYaw = building.eulerAngles.y;
        }

        public void RotateSelected(float degrees)
        {
            if (selected == null) return;
            selectedYaw = (selectedYaw + degrees) % 360f;
            selected.rotation = Quaternion.Euler(0f, selectedYaw, 0f);
        }

        public void SaveLayout()
        {
            savedBuildings.Clear();
            foreach (Transform child in buildingRoot)
                savedBuildings.Add(new BaseBuildingData(child.name, child.name, child.position, child.eulerAngles.y));
            BaseLayoutStore.Save(savedBuildings);
        }

        private void TrySelectOrBeginMove()
        {
            var ray = overviewCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out var hit, 500f))
            {
                var candidate = hit.transform;
                while (candidate != null && candidate.parent != buildingRoot)
                    candidate = candidate.parent;
                if (candidate != null && candidate.parent == buildingRoot)
                    SelectBuilding(candidate);
            }
        }

        private void MoveSelected()
        {
            var ray = overviewCamera.ScreenPointToRay(Input.mousePosition);
            var hits = Physics.RaycastAll(ray, 500f, groundMask);
            if (hits.Length == 0) return;
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            var groundHit = default(RaycastHit);
            var foundGround = false;
            foreach (var candidateHit in hits)
            {
                if (candidateHit.transform == null || candidateHit.transform.IsChildOf(buildingRoot)) continue;
                groundHit = candidateHit;
                foundGround = true;
                break;
            }
            if (!foundGround) return;
            var point = groundHit.point;
            if (snapToGrid)
            {
                point.x = Mathf.Round(point.x / gridSize) * gridSize;
                point.z = Mathf.Round(point.z / gridSize) * gridSize;
            }
            point.y = placementHeight;
            if (new Vector2(point.x, point.z).magnitude <= placementRadius)
                selected.position = point;
        }

        private void FinishMove()
        {
            if (selected == null) return;
            SaveLayout();
            selected = null;
        }
    }
}