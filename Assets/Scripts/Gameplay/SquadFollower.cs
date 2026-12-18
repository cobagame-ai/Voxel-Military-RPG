using UnityEngine;

namespace VoxelMilitaryRPG.Gameplay
{
    public sealed class SquadFollower : MonoBehaviour
    {
        [SerializeField] private Transform leader;
        [SerializeField] private Vector3 formationOffset;
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float turnSpeed = 8f;

        public void SetLeader(Transform target, Vector3 offset)
        {
            leader = target;
            formationOffset = offset;
        }

        private void Update()
        {
            if (leader == null) return;
            var destination = leader.position + leader.right * formationOffset.x + leader.forward * formationOffset.z;
            destination.y = transform.position.y;
            var delta = destination - transform.position;
            if (delta.sqrMagnitude > 0.12f)
            {
                transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);
                var facing = Vector3.ProjectOnPlane(delta, Vector3.up);
                if (facing.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(facing), turnSpeed * Time.deltaTime);
            }
        }
    }
}