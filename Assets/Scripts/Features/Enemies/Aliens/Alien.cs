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
    public class Alien : MonoBehaviour, IEnemy, IDamageable, IPoolable<Alien>
    {
        public event Action<Alien> OnDeath;

        public AlienData AlienData { get; set; }
        public Rigidbody2D Rb { get; set; }
        public CheckObjectVisibility ObjVisibility { get; set; }
        public Collider2D Collider { get; set; }

        private bool _isDead;  

        private void Awake()
        {
            AlienData = GetComponent<AlienData>();
            Rb = GetComponent<Rigidbody2D>();
            ObjVisibility = GetComponent<CheckObjectVisibility>();
            Collider = GetComponent<Collider2D>();
        }

        /// <summary>
        /// Method to reset the alien each time spawns.Called from PoolManager
        /// </summary>
        public void Initialize()
        {
            if (AlienData != null)
            {
                _isDead = false;
                AlienData.Reset();
                StartCoroutine(WaitEnableAlien());
            }
        }

        /// <summary>
        /// Alien can't attack the player at start for some time to avoid collisions with the player too fast if it spawns very near the player
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitEnableAlien()
        {
            yield return new WaitForSeconds(AlienDataSO.Instance.DisabledTimeAtStart);
            AlienData.CanAttack = true;
        }

        public void TakeDamage(float damage)
        {
            //Check if isDead is still false. If it is already dead don't process any logic.
            if (AlienData != null && !_isDead)
            {
                _isDead = AlienData.ModifyAlienLife(damage);
                if (_isDead)
                {
                    Die();
                }
            }
        }

        private void Die()
        {
            OnDeath?.Invoke(this);
        }
    }
}
