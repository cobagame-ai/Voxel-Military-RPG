using UnityEngine;

namespace VoxelMilitaryRPG.Gameplay
{
    public sealed class ObjectiveSequence : MonoBehaviour
    {
        [System.Serializable]
        public sealed class Objective
        {
            public string title;
            public Transform marker;
            public float captureRadius = 4f;
            public float captureSeconds = 3f;
            [HideInInspector] public float progress;
            [HideInInspector] public bool complete;
        }

        [SerializeField] private Transform player;
        [SerializeField] private Objective[] objectives;
        private int currentIndex;
        private int experience;

        public string CurrentTitle => IsComplete ? "Mission complete" : objectives[currentIndex].title;
        public float CurrentProgress => IsComplete ? 1f : objectives[currentIndex].progress / Mathf.Max(0.1f, objectives[currentIndex].captureSeconds);
        public int Experience => experience;
        public bool IsComplete => objectives == null || objectives.Length == 0 || currentIndex >= objectives.Length;

        public void Initialize(Transform playerTransform, Objective[] sequence)
        {
            player = playerTransform;
            objectives = sequence;
            currentIndex = 0;
            experience = 0;
        }

        private void Update()
        {
            if (player == null || IsComplete) return;
            var objective = objectives[currentIndex];
            if (objective.marker == null) return;
            var close = Vector3.Distance(player.position, objective.marker.position) <= objective.captureRadius;
            objective.progress = Mathf.MoveTowards(objective.progress, close ? objective.captureSeconds : 0f, Time.deltaTime);
            if (objective.progress >= objective.captureSeconds)
            {
                objective.complete = true;
                objective.marker.gameObject.SetActive(false);
                experience += 100;
                currentIndex++;
            }
        }
    }
}