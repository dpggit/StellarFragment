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
    [CreateAssetMenu(fileName = "AlienDataSO", menuName = "ScriptableObjects/AlienData")]
    public class AlienDataSO : ScriptableSingleton<AlienDataSO>
    {
        [Header("Base Alien parameters")]
        [Space]
        [SerializeField] private float _baseHealth = 100f; public float BaseHealth => _baseHealth;
        [SerializeField] private float _baseSpeed = 6f; public float BaseSpeed => _baseSpeed;
        [SerializeField] private float _baseDamage = 6f; public float BaseDamage => _baseDamage;
        [SerializeField] private float _changeDirFrequency = 3f; public float ChangeDirFrequency => _changeDirFrequency;

        [Header("Shooting")]
        [Space]
        //Every enemy can have different shoot values, that is why shoot values are set in the enemy SO like this Alien SO
        [SerializeField] private float _shootingFrequency = 3f; public float ShootingFrequency => _shootingFrequency;
        [SerializeField] private float _shootMaxDistance = 100f; public float ShootMaxDistance => _shootMaxDistance;
        [SerializeField] private float _shootSpeed = 10f; public float ShootSpeed => _shootSpeed;

        [Header("Movement")]
        [Space]
        [Tooltip("The lower the higher chance the alien changes of direction")]
        [Range(0f, 1f)]
        [SerializeField] private float _chanceToFailChangingDirection = 0.7f; public float ChanceToFailChangingDirection => _chanceToFailChangingDirection;

        [Header("Attack")]
        [Space]
        [Tooltip("Chance to fail the player")]
        [Range(0f, 1f)]
        [SerializeField] private float _chanceToFailTargetPlayer = 0.5f; public float ChanceToFailTargetPlayer => _chanceToFailTargetPlayer;

        [Header("Spawn")]
        [Space]
        [Tooltip("Seconds that must pass before can spawn again")]
        [SerializeField] private float _spawnDelay = 15f; public float SpawnDelay => _spawnDelay;
        [Tooltip("Time in which the alien cannot attack at start to avoid hitting the player as soon as spawns very near the player")]
        [SerializeField] private float _disabledTimeAtStart = 5f; public float DisabledTimeAtStart => _disabledTimeAtStart;
        [Tooltip("Minimum Sqr distance to the player when the alien spawns to avoid a collision. I use Sqr distance because it is faster to calculate.")]
        [SerializeField] private float _minSqrDistFromPlayerWhenSpawns = 100f; public float MinSqrDistFromPlayerWhenSpawns => _minSqrDistFromPlayerWhenSpawns;
        [Tooltip("Every level wave the player passes increase the chance to find more aliens. This value modifies that chance.")]
        [SerializeField] private float _waveLevelModifier = 0.03f; public float WaveLevelModifier => _waveLevelModifier;
        [Tooltip("The lower the higher chance an alien spawns. This value is modified in code, the higher the level wave is the more likely is to spawn")]
        [Range(0f, 1f)]
        [SerializeField] private float _baseChanceToFailToSpawn = 0.95f; public float BaseChanceToFailToSpawn => _baseChanceToFailToSpawn;
        [Tooltip("X the initial pool, and Y the maximum pool, after X will instantiate more objects manually")]
        [SerializeField] private Vector2Int _poolNumberRange = new Vector2Int(10, 20); public Vector2Int PoolNumberRange => _poolNumberRange;
        [SerializeField] private Alien _prefab; public Alien Prefab => _prefab;
    }
}