using System;
using LethalFactory.Player;
using UnityEngine;

namespace LethalFactory.Collectibles
{
    public class Collectible : MonoBehaviour
    {
        public static event Action<Collectible> AnyCollected;

        [SerializeField] private string displayName = "Chatarra";
        [SerializeField] private AudioClip pickupSound;
        [SerializeField, Range(0f, 1f)] private float pickupVolume = 0.8f;

        public string DisplayName => displayName;

        private void OnTriggerEnter(Collider other)
        {
            // Solo el jugador puede recogerlo
            if (other.GetComponentInParent<PlayerCharacter>() == null) return;

            if (pickupSound != null)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);

            AnyCollected?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
