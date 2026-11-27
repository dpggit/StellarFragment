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
using System.Collections;

namespace StellarFragment
{
    public class AsteroidsSpawn : MonoBehaviour
    {
        /// <summary>
        /// Spawns an asteroid. When an asteroid big enough is destroyed spawns more asteroids of smaller size which have a asteroidParent value
        /// </summary>
        /// <param name="position"></param>
        /// <param name="asteroidsPool"></param>
        /// <param name="asteroidParent"></param>
        public Asteroid SpawnAsteroid(Vector3 position, GenericsPools<Asteroid> asteroidsPool, Asteroid asteroidParent)
        {
            //Get shows the asteroid in the game
            Asteroid asteroid = asteroidsPool.Get();
            if (asteroid != null)
            {
                if (asteroidParent != null)
                {
                    asteroid.transform.position = asteroidParent.transform.position;
                    asteroid.transform.localScale = asteroidParent.transform.localScale * 0.7f;
                    asteroid.AsteroidData.ActualSpeed *= AsteroidDataSO.Instance.SpeedIncrementInSubdivisions;
                }
                else
                {
                    asteroid.transform.position = position;
                    asteroid.transform.localScale = Vector3.one;
                }
                asteroid.AsteroidData.Direction = Utils.GetRandom2DDirection();
                if (asteroid.transform.localScale.x < 1f && asteroid.transform.localScale.x > 0.5f) asteroid.AsteroidData.ActualLife = AsteroidDataSO.Instance.BaseLife * 0.5f;
                else if (asteroid.transform.localScale.x < 0.5f) asteroid.AsteroidData.ActualLife = AsteroidDataSO.Instance.BaseLife * 0.2f;
                else asteroid.AsteroidData.ActualLife = AsteroidDataSO.Instance.BaseLife;
                return asteroid;
            }
            return null;
        }

        public void DespawnAsteroid(GenericsPools<Asteroid> asteroidsPool, Asteroid asteroid)
        {
            asteroidsPool.Release(asteroid);
        }
    }
}
