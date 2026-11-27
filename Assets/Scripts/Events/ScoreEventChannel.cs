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
    /// To update the score when you set life to zero to certain targets
    /// Used ScriptableObject Event Channel to broadcast the life change.
    /// This allows low-level enemy scripts to notify the high-level GameManager 
    /// without holding a direct reference to it, keeping the systems decoupled.
    /// </summary>
    [CreateAssetMenu(fileName = "UpdateScoreEventChannel", menuName = "Events/Score Event Channel")]
    public class ScoreEventChannel : ScriptableObject
    {
        public event Action<float, IScoreable> OnTargetLifeChanged;

        public void LifeChange(float actualLife, IScoreable scoreableType)
        {
            OnTargetLifeChanged?.Invoke(actualLife, scoreableType);
        }
    }
}