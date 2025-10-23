
using Unity.FPS.Game;
using UnityEngine;
using static UnityEngine.ParticleSystem;

namespace Unity.FPS.Gameplay
{

    public class HealthPickup : Pickup

    {
        public ParticleSystem Particles;


        [Header("Parameters")] [Tooltip("Amount of health to heal on pickup")]
        public float HealAmount;

        protected override void OnPicked(PlayerCharacterController player)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth && playerHealth.CanPickup())
            {
                playerHealth.Heal(HealAmount);
                PlayPickupFeedback();
                if (Particles != null) 
                {
                    Particles.Play();
                    Destroy(gameObject, 1f);
                }
                else { Destroy(gameObject); }
            }
        }
    }
}

