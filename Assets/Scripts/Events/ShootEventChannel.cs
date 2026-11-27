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
    /// <summary>
    /// Global event channel used to decouple shooting instigators (Player/Enemies) 
    /// from mechanics handling the execution
    /// </summary>
    [CreateAssetMenu(fileName = "NewShootEventChannel", menuName = "Events/Shoot Event Channel")]
    public class ShootEventChannel : ScriptableObject
    {
        public event Action<bool, float, float, float, Vector3, Vector3> OnShootRequested;

        public void RaiseEvent(bool isEnemyShoot, float damage, float speed, float maxDistance, Vector3 spawnPosition, Vector3 shootDirection)
        {
            OnShootRequested?.Invoke(isEnemyShoot, damage, speed, maxDistance, spawnPosition, shootDirection);
        }
    }
}
