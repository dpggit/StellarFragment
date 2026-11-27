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
using UnityEngine.SocialPlatforms.Impl;

namespace StellarFragment
{
    [CreateAssetMenu(fileName = "GamePlayStateSO", menuName = "ScriptableObjects/GamePlayState")]
    public class GamePlayStateSO : ScriptableSingleton<GamePlayStateSO>
    {
        [SerializeField] private int _pointsPerAsteroidShoot = 100; public int PointsPerAsteroidShoot => _pointsPerAsteroidShoot;
        [SerializeField] private int _pointsPerAlienShoot = 500; public int PointsPerAlienShoot => _pointsPerAlienShoot;
        [SerializeField] private float _timeDelayToRestartGame = 3f; public float TimeDelayToRestartGame => _timeDelayToRestartGame;

        public bool GameIsOver {get; set;}
        public int Score { get; set; }
        public int WaveLevel { get; set; }

        /// <summary>
        /// Reset the dynamic properties to the default values
        /// </summary>
        public void Reset()
        {
            GameIsOver = false;
            Score = 0;
            WaveLevel = 0;
        }
    }
}
