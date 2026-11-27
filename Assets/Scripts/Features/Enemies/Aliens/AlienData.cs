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
using System;

namespace StellarFragment
{
    public class AlienData : MonoBehaviour,IScoreable
    {
        [SerializeField] private ScoreEventChannel _scoreEventChannel;

        public Vector2 Direction { get; set; }
        public float ActualLife { get; set; }
        //Each alien can't attack some time after they spawn
        public bool CanAttack { get; set; }
        public float LastTimeChangedDir { get; set; }

        public bool ModifyAlienLife(float amount)
        {
            ActualLife -= amount;
            _scoreEventChannel.LifeChange(ActualLife, this);
            if (ActualLife <= 0) return true;
            return false;
        }

        public void Reset()
        {
            CanAttack = false;
            ActualLife = AlienDataSO.Instance.BaseHealth;
        }
    }
}
