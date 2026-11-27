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
using UnityEngine;

namespace StellarFragment
{
    public class ShootData : MonoBehaviour
    {
        //Speed, damage and maxDistance can be changed from different entities, like the Player and the aliens
        public float Speed { get; set; }
        public float Damage { get; set; }
        public float MaxDistance { get; set; }
        /// <summary>
        /// The distance that the shoot has moved
        /// </summary>
        public float ActualDistance { get; set; }

        public Vector2 Direction { get; set; }
        public bool IsEnemyShoot { get; set; }

        /// <summary>
        /// Just ActualDistance is reset because the other values are reset when the emitter emits them
        /// </summary>
        public void Reset()
        {
            ActualDistance = 0;
        }
    }
}
