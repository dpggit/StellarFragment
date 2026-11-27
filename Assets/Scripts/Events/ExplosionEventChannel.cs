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

/// <summary>
/// Event raised when an explosion needs to be triggered in the world.
/// Decouples explosive objects from the systems that handle explosion like the shoot in this case
/// </summary>
[CreateAssetMenu(fileName = "NewExplosionEventChannel", menuName = "Events/Explosion Event Channel")]
public class ExplosionEventChannel : ScriptableObject
{
    public event Action<Vector3> OnExplosionRequested;

    public void RaiseEvent(Vector3 spawnPosition)
    {
        OnExplosionRequested?.Invoke(spawnPosition);
    }
}
