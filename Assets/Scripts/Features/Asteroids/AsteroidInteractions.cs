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
    public class AsteroidInteractions : MonoBehaviour, ICollidable, IScoreable
    {
        [SerializeField] private ExplosionEventChannel _explosionEventChannel;

        private Asteroid _asteroid;

        private void Awake()
        {
            _asteroid = GetComponent<Asteroid>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            OnCollide(other);
        }

        public void OnCollide(Collider2D other)
        {
            if (other.TryGetComponent<ShootData>(out ShootData shootData))
            {
                _explosionEventChannel.RaiseEvent(other.transform.position);
                _asteroid.TakeDamage(shootData.Damage);
            }
        }
    }
}
