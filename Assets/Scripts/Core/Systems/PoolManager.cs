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
using UnityEngine.Pool;

namespace StellarFragment
{
    /// <summary>
    /// Generic class to avoid repeating the same methods in all classes that use object pooling
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class PoolManager<T> : MonoBehaviour where T : MonoBehaviour, IPoolable<T>
    {
        protected GenericsPools<T> Pool;

        protected void OnSpawned(T poolable)
        {
            poolable.Initialize();
            poolable.OnDeath += HandleDeath;
        }

        protected void OnDespawned(T poolable)
        {
            poolable.OnDeath -= HandleDeath;
        }

        protected virtual void HandleDeath(T obj)
        {
            Pool.Release(obj);
        }
    }
}
