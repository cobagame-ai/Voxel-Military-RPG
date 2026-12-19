using UnityEngine;

namespace VoxelMilitaryRPG.Gameplay
{
    public sealed class GameplayBootstrap : MonoBehaviour
    {
        private static Material MakeMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null) throw new System.InvalidOperationException("No compatible Lit shader is available. Check the active render pipeline.");
            var material = new Material(shader);
            material.color = color;
            return material;
        }

        private void Start()
        {
            var groundMat = MakeMaterial(new Color(0.22f, 0.28f, 0.22f));
            var concreteMat = MakeMaterial(new Color(0.34f, 0.38f, 0.39f));
            var darkMat = MakeMaterial(new Color(0.12f, 0.17f, 0.19f));
            var accentMat = MakeMaterial(new Color(0.16f, 0.8f, 0.62f));
            var squadMat = MakeMaterial(new Color(0.18f, 0.34f, 0.42f));

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "TrainingGround";
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.GetComponent<Renderer>().material = groundMat;

            CreateBlock("Barracks", new Vector3(-10f, 1.5f, 8f), new Vector3(8f, 3f, 6f), concreteMat);
            CreateBlock("CommandPost", new Vector3(11f, 2f, 9f), new Vector3(7f, 4f, 7f), darkMat);
            CreateBlock("Storage", new Vector3(-12f, 1f, -10f), new Vector3(6f, 2f, 8f), concreteMat);
            CreateBlock("CoverA", new Vector3(2f, 0.7f, 7f), new Vector3(5f, 1.4f, 1.2f), darkMat);
            CreateBlock("CoverB", new Vector3(7f, 0.7f, -4f), new Vector3(1.2f, 1.4f, 5f), darkMat);

            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.15f, -18f);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            var pivot = new GameObject("CameraPivot").transform;
            pivot.SetParent(player.transform, false);
            pivot.localPosition = new Vector3(0f, 1.58f, 0f);
            var existingCamera = Camera.main;
            if (existingCamera == null)
            {
                var cameraObject = new GameObject("PlayerCamera");
                cameraObject.tag = "MainCamera";
                existingCamera = cameraObject.AddComponent<Camera>();
            }
            existingCamera.transform.SetParent(pivot, false);
            existingCamera.transform.localPosition = Vector3.zero;
            existingCamera.transform.localRotation = Quaternion.identity;
            existingCamera.fieldOfView = 76f;
            var fps = player.AddComponent<FpsPlayerController>();
            fps.Initialize(pivot);

            CreateSquadMember("Squad_Alpha", player.transform, new Vector3(-1.6f, 0f, -2.2f), squadMat);
            CreateSquadMember("Squad_Bravo", player.transform, new Vector3(1.6f, 0f, -2.2f), squadMat);

            var sequence = gameObject.AddComponent<ObjectiveSequence>();
            var objectives = new ObjectiveSequence.Objective[]
            {
                MakeObjective("Secure the forward relay", new Vector3(0f, 0f, -3f), accentMat),
                MakeObjective("Restore the command link", new Vector3(14f, 0f, 4f), accentMat),
                MakeObjective("Recover the field data", new Vector3(-13f, 0f, 13f), accentMat)
            };
            sequence.Initialize(player.transform, objectives);
            var hud = gameObject.AddComponent<GameplayHud>();
            hud.Initialize(fps, sequence);

            var light = FindAnyObjectByType<Light>();
            if (light == null) light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.52f);
        }

        private static void CreateBlock(string name, Vector3 position, Vector3 scale, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().material = material;
        }

        private static void CreateSquadMember(string name, Transform leader, Vector3 offset, Material material)
        {
            var member = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            member.name = name;
            member.transform.position = leader.position + offset;
            member.transform.localScale = new Vector3(0.72f, 0.9f, 0.72f);
            member.GetComponent<Renderer>().material = material;
            var collider = member.GetComponent<CapsuleCollider>();
            if (collider != null) Destroy(collider);
            member.AddComponent<SquadFollower>().SetLeader(leader, offset);
        }

        private static ObjectiveSequence.Objective MakeObjective(string title, Vector3 position, Material material)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "Objective - " + title;
            marker.transform.position = position + Vector3.up * 0.45f;
            marker.transform.localScale = new Vector3(1.1f, 0.45f, 1.1f);
            marker.GetComponent<Renderer>().material = material;
            return new ObjectiveSequence.Objective { title = title, marker = marker.transform, captureRadius = 4.5f, captureSeconds = 3f };
        }
    }
}