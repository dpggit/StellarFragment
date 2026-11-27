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
    public static class Utils
    {
        /// <summary>
        /// Generates a random 2D direction based on the axes of a camera
        /// </summary>
        public static Vector3 GetRandom2DDirection()
        {
            if (CameraManager.Instance.MainCamera == null)
            {
                Debug.Assert(false, "The cam provided is null!");
                return Vector3.zero;
            }
            return CameraManager.Instance.transform.right * Random.Range(-1f, 1f) + CameraManager.Instance.transform.up * Random.Range(-1f, 1f);
        }

        /// <summary>
        /// Returns a random viewport position which doesn't include the center, where the player spawns
        /// </summary>
        /// <param name="playerT"></param>
        /// <returns></returns>
        private static Vector3 RandomViewportPos(Transform playerT)
        {
            float randomX = 0f;
            float randomY = 0f;

            // Random area of the Viewport (0 = left, 1 = right, 2 = down, 3 = up)
            int zonaAleatoria = UnityEngine.Random.Range(0, 4);

            // Viewport z is the distance from camera, so I calculate the distance from camera to player to have the asteroids in the same plane as the player
            float z = Mathf.Abs(CameraManager.Instance.MainCamera.transform.position.z - playerT.position.z);

            switch (zonaAleatoria)
            {
                case 0: 
                    randomX = UnityEngine.Random.Range(0.0f, 1f - PlayerDataSO.Instance.SafeViewportDistAroundPlayer);
                    randomY = UnityEngine.Random.Range(0.0f, 1.0f);
                    break;

                case 1: 
                    randomX = UnityEngine.Random.Range(PlayerDataSO.Instance.SafeViewportDistAroundPlayer, 1.0f);
                    randomY = UnityEngine.Random.Range(0.0f, 1.0f);
                    break;

                case 2: 
                    randomX = UnityEngine.Random.Range(0, 1f);
                    randomY = UnityEngine.Random.Range(0.0f, 1f - PlayerDataSO.Instance.SafeViewportDistAroundPlayer);
                    break;

                case 3: 
                    randomX = UnityEngine.Random.Range(0, 1f);
                    randomY = UnityEngine.Random.Range(PlayerDataSO.Instance.SafeViewportDistAroundPlayer, 1.0f);
                    break;
            }

            return new Vector3(randomX, randomY, z);
        }

        public static Vector3 RandomPosOnScreen(Transform playerT)
        {
            Vector3 randPosWorld = CameraManager.Instance.MainCamera.ViewportToWorldPoint(RandomViewportPos(playerT));
            return randPosWorld;
        }
    }
}
