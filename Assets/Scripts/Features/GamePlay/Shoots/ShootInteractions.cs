/* ==========================================
 * Project: Stellar Fragment, 2D game similar to Asteroids
 * Architecture: SOLID + MVC
 * Unity Version: 6.3.8
 * Copyright (c) 2026 [Diego Pena Gayo]. 
 * All rights reserved.
 * 
 * This code is proprietary and confidential. Unauthorized copying, 
 * modification, or distribution of this file via any medium is strictly 
 * prohibited without the express written permission of the author.
 * ========================================== */

using UnityEngine;

namespace StellarFragment
{
    public class ShootInteractions : MonoBehaviour, ICollidable
    {
        [Tooltip("Event raised when an explosion needs to be triggered in the world. Decouples explosive objects from the systems that handle explosion like the shoot in this case")]
        [SerializeField] private ExplosionEventChannel _explosionEventChannel;

        Shoot shoot;

        private void Awake()
        {
            shoot = GetComponent<Shoot>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            OnCollide(other);
        }

        public void OnCollide(Collider2D other)
        {
            if (!other.GetComponent<ShootData>())
            {
                shoot.Die();
            }
        }
    }
}
