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
    public class ShootsSpawn : MonoBehaviour
    {
        public void SpawnShoot(bool isEnemyShoot, float damage, float speed, float maxDistance, Vector3 position, Vector3 direction, GenericsPools<Shoot> shootsPool)
        {
            Shoot shoot = shootsPool.Get();
            if (shoot != null)
            {
                shoot.ShootData.IsEnemyShoot = isEnemyShoot;
                shoot.ShootData.Damage = damage;
                shoot.ShootData.Speed = speed;
                shoot.ShootData.MaxDistance = maxDistance;
                shoot.transform.position = position;
                shoot.ShootData.Direction = direction;
            }
        }

        public void DespawnShoot(GenericsPools<Shoot> shootsPool, Shoot shoot)
        {
            shootsPool.Release(shoot);
        }
    }
}
