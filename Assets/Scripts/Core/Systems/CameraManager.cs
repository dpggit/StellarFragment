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
using System.Collections;

namespace StellarFragment
{
    public class CameraManager : MonoBehaviour
    {
        // Singleton for global access. I use this instead Camera.main for optimization because it is used in other scripts
        public static CameraManager Instance { get; private set; }

        [SerializeField] private Camera _mainCamera; public Camera MainCamera => _mainCamera;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                // Avoid duplicates destroying this object in case already exists a CameraManager
                Destroy(gameObject); 
                return;
            }
        }

        private void OnDestroy()
        {
            // To avoid getting a missing reference in case it is destroyed but some script still uses it
            // Check that it is this instance the one that is set to null and not the old one
            if (Instance == this)
            {
                // A static variable need to set the value to null in case you don't use it anymore
                Instance = null;
            }
        }
    }
}