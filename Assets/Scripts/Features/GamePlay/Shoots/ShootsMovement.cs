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

using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

namespace StellarFragment
{
    public class ShootsMovement : MonoBehaviour
    {
        public void MoveShoot(Shoot shoot, GenericsPools<Shoot> shootsPool)
        {
            if (shoot.gameObject.activeInHierarchy)
            {
                shoot.ShootData.ActualDistance += shoot.ShootData.Speed * Time.fixedDeltaTime;

                if (shoot.ShootData.ActualDistance < shoot.ShootData.MaxDistance)
                {
                    shoot.Rb.linearVelocity = shoot.ShootData.Direction * shoot.ShootData.Speed;
                }
                else
                {
                    shoot.Die();
                }
            }
        }
    }
}
