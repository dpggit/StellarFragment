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
    /// <summary>
    /// Unified type for damageable objects. 
    /// Allows projectiles or damage systems to interact with a single interface 
    /// instead of checking for multiple component types individually.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(float amount);
    }

}
