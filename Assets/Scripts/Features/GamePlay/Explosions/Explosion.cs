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
    [RequireComponent(typeof(ParticleSystem))]
    [RequireComponent(typeof(AudioSource))]
    public class Explosion : MonoBehaviour, IPoolable<Explosion>
    {
        public ParticleSystem ParticleSystem { get; set; }
        public AudioSource AudioSource { get; set; }
        public event Action<Explosion> OnDeath;

        private void Awake()
        {
            ParticleSystem = GetComponent<ParticleSystem>();
            AudioSource = GetComponent<AudioSource>();
        }

        public void Initialize()
        {
        }

        public void Die()
        {
            OnDeath?.Invoke(this);
        }
    }
}
