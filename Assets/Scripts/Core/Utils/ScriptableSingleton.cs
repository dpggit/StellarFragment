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

using System.Text;
using UnityEngine;

/// <summary>
/// Used as parent class for ScriptableObject classes to use Singleton pattern
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class ScriptableSingleton<T> : ScriptableObject where T : ScriptableObject
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                throw new System.Exception($"[CRITICAL]: The instance {typeof(T).Name} has not been initialized");
            }
            return _instance;
        }
    }

    /// <summary>
    /// Sets the value of the singleton instance
    /// </summary>
    public void Initialize()
    {
        _instance = this as T;
    }
}

