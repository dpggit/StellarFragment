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

/// <summary>
/// Used so that the game can be tested in the editor or in a PC build easily using keyboard and mouse
/// </summary>
public class PlatformUIController : MonoBehaviour
{
    private void Awake()
    {
        #if UNITY_EDITOR || UNITY_STANDALONE
            gameObject.SetActive(false);
        #elif UNITY_ANDROID || UNITY_IOS
            gameObject.SetActive(true);
        #endif
    }
}
