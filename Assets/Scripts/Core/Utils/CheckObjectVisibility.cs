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
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace StellarFragment
{
    public class CheckObjectVisibility : MonoBehaviour
    {
        [Tooltip("Margen extra en unidades de Viewport que se suma al tamaño real del objeto (0.02 = 2% extra de pantalla). Ideal para absorber las puntas al rotar.")]
        [SerializeField] private float _safetyPadding = 0.02f;

        private float _screenThreshold;

        private Rigidbody2D _rb;
        private ShootData _shootData;

        private void Start()
        {
            if(TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            {
                _rb = rb;
            }
            //Assert is not used in build
            Debug.Assert(_rb != null, "There is no rigidbody 2D in a CheckObjectVisibility script");
            if (TryGetComponent<ShootData>(out ShootData shootData))
            {
                _shootData = shootData;
            }
            CalculateDynamicThresholdWithPadding();
        }

        /// <summary>
        /// We calculate the width of the sprite in viewport coordinates so that don't dissapear in the middle of the object when goes beyond the screen border
        /// </summary>
        private void CalculateDynamicThresholdWithPadding()
        {
            SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                //World position of the center of the sprite
                Vector3 center = spriteRenderer.bounds.center;
                Vector3 extents = spriteRenderer.bounds.extents;

                //World position of the right edge of the sprite considering the sprite has similar width and height
                Vector3 rightEdgeWorld = new Vector3(center.x + extents.x, center.y, center.z);

                //Calculate the viewport positions
                Vector3 centerViewport = CameraManager.Instance.MainCamera.WorldToViewportPoint(center);
                Vector3 rightEdgeViewport = CameraManager.Instance.MainCamera.WorldToViewportPoint(rightEdgeWorld);

                //Calculate the width of the sprite from the center in viewport coordinates
                float exactRadioViewport = Mathf.Abs(rightEdgeViewport.x - centerViewport.x);
                _screenThreshold = exactRadioViewport + _safetyPadding;
            }
            else
            {
                // Fallback por si el objeto se instancia sin gráficos en el primer frame
                _screenThreshold = 0.1f;
            }
        }

        /// <summary>
        /// Check if the object has passed the border of the screen and in that case make it reappear in the other side
        /// </summary>
        public void CheckVisibility()
        {
            if(CameraManager.Instance == null || _rb == null)
            {
                return;
            }
            //Dont apply for alien shoots
            if (_shootData != null)
            {
                if (_shootData.IsEnemyShoot) return;
            }
            bool changed = false;
            //Translate the object position to 0 to 1 viewport coordinates and then see if the coordinates go beyond 0 or 1 and if that happens invert the value, from 1 to 0 and 0 to 1
            Vector3 viewportPosition = CameraManager.Instance.MainCamera.WorldToViewportPoint(_rb.position);
            float vpx = viewportPosition.x;
            float vpy = viewportPosition.y;
            if (viewportPosition.x >= 1f + _screenThreshold || viewportPosition.x <= -_screenThreshold)
            {
                if (vpx > 1) vpx = 0;
                if (vpx < 0) vpx = 1;
                changed = true;
            }
            if (viewportPosition.y >= 1f + _screenThreshold || viewportPosition.y <= -_screenThreshold)
            {
                if (vpy > 1) vpy = 0;
                if (vpy < 0) vpy = 1;
                changed = true;
            }
            //Translate the viewport coordinates to world coordinates and set the object to that position
            if (changed)
            {
                _rb.position = CameraManager.Instance.MainCamera.ViewportToWorldPoint(new Vector3(vpx, vpy, viewportPosition.z));
            }
        }
    }
}
