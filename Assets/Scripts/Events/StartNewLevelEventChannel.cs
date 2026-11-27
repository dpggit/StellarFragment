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
    /// Global event channel used to broadcast that the new level has started in other scripts without using bidirectional coupled references
    /// </summary>
    [CreateAssetMenu(fileName = "StartNewLevelEventChannel", menuName = "Events/Start New Level Event Channel")]
    public class StartNewLevelEventChannel : ScriptableObject
    {
        public event Action OnStartNewLevel;

        public void RaiseEvent()
        {
            OnStartNewLevel?.Invoke();
        }
    }
}
