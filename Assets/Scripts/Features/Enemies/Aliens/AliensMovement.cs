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
    public class AliensMovement : MonoBehaviour
    {
        public void Move(Alien a)
        {
            if (Time.time > a.AlienData.LastTimeChangedDir + AlienDataSO.Instance.ChangeDirFrequency)
            {
                if (Random.value > AlienDataSO.Instance.ChanceToFailChangingDirection)
                {
                    a.AlienData.LastTimeChangedDir = Time.time;
                    a.AlienData.Direction = Utils.GetRandom2DDirection();
                    a.Rb.linearVelocity = (Vector2)a.AlienData.Direction * AlienDataSO.Instance.BaseSpeed;
                }
            }
        }
    }
}
