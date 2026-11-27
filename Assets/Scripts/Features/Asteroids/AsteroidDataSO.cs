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
    [CreateAssetMenu(fileName = "AsteroidDataSO", menuName = "ScriptableObjects/AsteroidData")]
    public class AsteroidDataSO : ScriptableSingleton<AsteroidDataSO>
    {
        //I use private with SerializeField to be able to see it in the inspector
        [SerializeField] private float _baseLife = 150f; public float BaseLife => _baseLife;
        [SerializeField] private float _baseSpeed; public float BaseSpeed => _baseSpeed;
        [SerializeField] private float _baseRotationSpeed; public float BaseRotationSpeed => _baseRotationSpeed;
        [Tooltip("The number of asteroids that will increase in each level wave")]
        [SerializeField] private int _extraAsteroidsPerLevel = 2; public int ExtraAsteroidsPerLevelnNumber => _extraAsteroidsPerLevel;
        [Tooltip("The number of asteroids that will spawn at start")]
        [SerializeField] private int _baseSpawnNumber = 10; public int BaseSpawnNumber => _baseSpawnNumber;
        [Tooltip("X the initial pool, and Y the maximum pool, after X will instantiate more objects manually")]
        [SerializeField] private Vector2Int _poolNumberRange = new Vector2Int(60, 100); public Vector2Int PoolNumberRange => _poolNumberRange;
        [Tooltip("When a asteroid is destroyed how many asteroids spawn")]
        [SerializeField] private int _subdivisions = 2; public int Subdivisions => _subdivisions;
        [Tooltip("The speed of asteroids that appear after the death of other asteroids increases")]
        [SerializeField] private float _speedIncrementInSubdivisions = 5f; public float SpeedIncrementInSubdivisions => _speedIncrementInSubdivisions;
        [Tooltip("The area size in Viewport (0-1) where the asteroids spawn")]
        [SerializeField] private Vector2 _asteroidsSpawnViewport = new Vector2(0.4f,0.8f); public Vector2 AsteroidsSpawnViewport => _asteroidsSpawnViewport;
        [SerializeField] private Asteroid _prefab; public Asteroid Prefab => _prefab;

        /// <summary>
        /// The number of asteroids that spawn each level increases and when game is over is reset
        /// </summary>
        public int ActualSpawnNumber { get; set; }

        /// <summary>
        /// Resets the dynamic values like the ActualSpawnNumber
        /// </summary>
        public void Reset()
        {
            ActualSpawnNumber = _baseSpawnNumber;
        }

        /// <summary>
        /// Raise the number of asteroids every time there is a new wave
        /// </summary>
        public void ChangeSpawnNumber()
        {
            ActualSpawnNumber += _extraAsteroidsPerLevel;
            if (ActualSpawnNumber < 0) ActualSpawnNumber = 0;
        }
    }
}