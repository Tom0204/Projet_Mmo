using UnityEngine;

namespace Mmo.Client.Network
{
    /// <summary>
    /// Caméra 3e personne minimale : suit la capsule locale avec un décalage fixe.
    /// Provisoire : une vraie caméra (rotation à la souris, collisions) viendra plus tard.
    /// </summary>
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new Vector3(0f, 6f, -8f);
        [SerializeField] private float smoothing = 10f;

        public Transform Target { get; set; }

        private void LateUpdate()
        {
            if (Target == null)
            {
                return;
            }

            Vector3 wanted = Target.position + offset;
            transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
            transform.LookAt(Target.position + (Vector3.up * 1f));
        }
    }
}
