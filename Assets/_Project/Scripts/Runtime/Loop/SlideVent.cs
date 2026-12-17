using Game.Player;
using UnityEngine;

namespace Game.Loop
{
    [DisallowMultipleComponent]
    public sealed class SlideVent : MonoBehaviour
    {
        [SerializeField, Tooltip("Ventilation qui sert de sortie.")]
        SlideVent destination;

        [SerializeField, Tooltip("Point où Malo ressort, dans les coordonnées locales de cette ventilation.")]
        Vector3 exitOffset = new(0f, 0.12f, 3f);

        void OnTriggerEnter(Collider other) => TryTeleport(other);
        void OnTriggerStay(Collider other) => TryTeleport(other);

        void TryTeleport(Collider other)
        {
            if (destination == null || destination == this || !destination.isActiveAndEnabled) return;

            var player = other.GetComponentInParent<PlayerController>();
            if (player == null || !player.ControlEnabled || player.State != PlayerState.GroundSliding) return;

            player.Teleport(destination.transform.TransformPoint(destination.exitOffset));
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.TransformPoint(exitOffset), 0.15f);
        }
    }
}
