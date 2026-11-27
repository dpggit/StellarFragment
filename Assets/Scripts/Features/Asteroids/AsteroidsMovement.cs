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
    public class AsteroidsMovement : MonoBehaviour
    {
        /// <summary>
        /// Moves the asteroid using physics, just need to call it at start
        /// </summary>
        /// <param name="a"></param>
        public void MoveAsteroid(Asteroid a)
        {
            a.Rb.linearVelocity = (Vector2)a.AsteroidData.Direction * a.AsteroidData.ActualSpeed;
            a.Rb.angularVelocity = a.AsteroidData.RotationSpeed;
        }
    }
}
