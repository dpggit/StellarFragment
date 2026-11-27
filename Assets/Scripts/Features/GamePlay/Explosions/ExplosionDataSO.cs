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
    [CreateAssetMenu(fileName = "ExplosionsDataSO", menuName = "ScriptableObjects/Explosions Data")]
    public class ExplosionDataSO : ScriptableSingleton<ExplosionDataSO>
    {
        //Time in seconds after which the explosion is disabled
        [SerializeField] private float _timeToBeDisabled = 1f; public float TimeToBeDisabled => _timeToBeDisabled;
        //X the initial pool, and Y the maximum pool, after X will instantiate more objects manually
        [SerializeField] private Vector2Int _spawnNumberRange = new Vector2Int(10, 20); public Vector2Int SpawnNumberRange => _spawnNumberRange;
        [SerializeField] private Explosion _prefab; public Explosion Prefab => _prefab;
    }
}
