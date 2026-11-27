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
    [CreateAssetMenu(fileName = "ShootDataSO", menuName = "ScriptableObjects/Shoot Data")]
    public class ShootDataSO : ScriptableObject
    {
        [Tooltip("X the initial pool, and Y the maximum pool, after X will instantiate more objects manually")]
        [SerializeField] private Vector2Int _spawnNumberRange = new Vector2Int(50, 100); public Vector2Int SpawnNumberRange => _spawnNumberRange;
        [SerializeField] private Shoot _prefab; public Shoot Prefab => _prefab;
    }
}
