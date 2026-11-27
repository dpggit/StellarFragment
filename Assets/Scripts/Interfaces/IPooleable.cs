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
using System;

namespace StellarFragment
{
    /// <summary>
    /// Should be assigned to the class that can handles the object pooling
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IPoolable<T>
    {
        event Action<T> OnDeath;
        void Initialize();
    }
}
