using UnityEngine;

namespace SimulationCourse
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -6f);

        private void LateUpdate()
        {
            Quaternion yaw = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
            transform.position = target.position + yaw * offset;
            transform.LookAt(target.position + yaw * Vector3.forward * 3f);
        }
    }
}
