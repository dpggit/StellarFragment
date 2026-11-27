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
    public class AsteroidData : MonoBehaviour, IScoreable
    {
        public Vector2 Direction { get; set; }
        public float ActualLife { get; set; }
        public float ActualSpeed { get; set; }
        public float RotationSpeed { get; set; }

        public bool ModifyAsteroidLife(float amount)
        {
            ActualLife -= amount;
            if (ActualLife <= 0)
            {
                ActualLife = 0;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            ActualLife = AsteroidDataSO.Instance.BaseLife;
            ActualSpeed = AsteroidDataSO.Instance.BaseSpeed;
            RotationSpeed = AsteroidDataSO.Instance.BaseRotationSpeed;
        }
    }
}
