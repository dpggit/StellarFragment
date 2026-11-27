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
    public class Shoot : MonoBehaviour, IPoolable<Shoot>
    {
        public event Action<Shoot> OnDeath;
        public ShootData ShootData { get; set; }
        public Rigidbody2D Rb { get; set; }
        public CheckObjectVisibility ObjVisibility { get; set; }

        private void Awake()
        {
            ShootData = GetComponent<ShootData>();
            Rb = GetComponent<Rigidbody2D>();
            ObjVisibility = GetComponent<CheckObjectVisibility>();
        }

        /// <summary>
        /// Called from in the Spawn method of PoolManager
        /// </summary>
        public void Initialize()
        {
            if (ShootData != null)
            {
                ShootData.Reset();
            }
        }

        /// <summary>
        /// Called when the shoot has moved enough distance and is active
        /// </summary>
        public void Die()
        {
            OnDeath?.Invoke(this);
        }
    }
}
