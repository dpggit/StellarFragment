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



using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StellarFragment
{
    public class Asteroid : MonoBehaviour, IDamageable, IPoolable<Asteroid>
    {
        [SerializeField] private ScoreEventChannel _scoreEventChannel;

        public event Action<Asteroid> OnDeath;

        public AsteroidData AsteroidData { get; set; }
        public Rigidbody2D Rb { get; set; }
        public CheckObjectVisibility ObjVisibility { get; set; }

        private bool _isDead;

        private void Awake() 
        {
            AsteroidData = GetComponent<AsteroidData>();
            Rb = GetComponent<Rigidbody2D>();
            ObjVisibility = GetComponent<CheckObjectVisibility>();
        }

        /// <summary>
        /// Method to reset the asteroid each time spawns.Called from PoolManager
        /// </summary>
        public void Initialize()
        {
            if (AsteroidData != null)
            {
                _isDead = false;
                AsteroidData.Reset();
            }
        }

        public void TakeDamage(float damage)
        {
            if (AsteroidData != null && !_isDead)
            {
                _isDead = AsteroidData.ModifyAsteroidLife(damage);
                _scoreEventChannel.LifeChange(AsteroidData.ActualLife, AsteroidData);
                if (_isDead)
                {
                    Die();
                }
            }
        }

        private void Die()
        {
            // The AsteroidsManager will be listening and will add this asteroid to the pool
            OnDeath?.Invoke(this);
        }
    }
}
