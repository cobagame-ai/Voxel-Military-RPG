using UnityEngine;

namespace VoxelMilitaryRPG.Gameplay
{
    public sealed class GameplayHud : MonoBehaviour
    {
        [SerializeField] private FpsPlayerController player;
        [SerializeField] private ObjectiveSequence objectives;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;

        public void Initialize(FpsPlayerController controller, ObjectiveSequence sequence)
        {
            player = controller;
            objectives = sequence;
        }

        private void OnGUI()
        {
            if (titleStyle == null)
            {
                titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = Color.white } };
            }
            GUI.color = new Color(0.04f, 0.07f, 0.1f, 0.78f);
            GUI.Box(new Rect(16, 16, 310, 112), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(30, 25, 280, 30), "FIELD OPERATIONS", titleStyle);
            GUI.Label(new Rect(30, 57, 280, 24), objectives != null ? "OBJECTIVE  " + objectives.CurrentTitle : "OBJECTIVE  Explore the area", bodyStyle);
            if (objectives != null)
            {
                GUI.Box(new Rect(30, 86, 260, 12), GUIContent.none);
                GUI.color = new Color(0.2f, 0.85f, 0.65f, 1f);
                GUI.Box(new Rect(32, 88, 256 * objectives.CurrentProgress, 8), GUIContent.none);
                GUI.color = Color.white;
                GUI.Label(new Rect(30, 101, 260, 22), "XP  " + objectives.Experience, bodyStyle);
            }
            if (player != null && Application.isMobilePlatform)
            {
                var center = new Vector2(100, Screen.height - 120);
                GUI.color = new Color(1f, 1f, 1f, 0.22f);
                GUI.DrawTexture(new Rect(center.x - 48, center.y - 48, 96, 96), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(new Rect(Screen.width - 290, Screen.height - 205, 250, 28), "Drag kiri: jalan  |  Drag kanan: lihat", bodyStyle);
                if (GUI.RepeatButton(new Rect(Screen.width - 260, Screen.height - 155, 112, 66), "SPRINT"))
                    player.SetSprint(true);
                if (GUI.Button(new Rect(Screen.width - 138, Screen.height - 155, 112, 66), "JUMP"))
                    player.QueueJump();
            }
            else
            {
                GUI.Label(new Rect(18, Screen.height - 42, 520, 28), "WASD: Move   Mouse: Look   Shift: Sprint   Space: Jump", bodyStyle);
            }
        }
    }
}