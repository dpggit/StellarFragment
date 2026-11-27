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
    public class ExplosionsManager : PoolManager<Explosion>
    {
        [SerializeField] private ExplosionDataSO _explosionsDataSO;
        [Tooltip("Event raised when an explosion needs to be triggered in the world. Decouples explosive objects from the systems that handle explosion like the shoot in this case")]
        [SerializeField] private ExplosionEventChannel _explosionEventChannel;

        public ExplosionsSpawn ExplosionsSpawn { get; set; }

        private void Start()
        {
            _explosionsDataSO.Initialize();
            ExplosionsSpawn = GetComponent<ExplosionsSpawn>();
            Pool = new GenericsPools<Explosion>(
                prefab: _explosionsDataSO.Prefab,
                poolInicial: _explosionsDataSO.SpawnNumberRange.x,
                poolMaximo: _explosionsDataSO.SpawnNumberRange.y,
                parent: transform,
                onGet: OnSpawned,        // Executed when you use .Get()
                onRelease: OnDespawned   // Executed when you use .Release()
            );
        }

        private void OnEnable()
        {
            if (_explosionEventChannel != null)
            {
                _explosionEventChannel.OnExplosionRequested += SpawnExplosion;
            }
        }

        private void OnDisable()
        {
            if (_explosionEventChannel != null)
            {
                _explosionEventChannel.OnExplosionRequested -= SpawnExplosion;
            }
        }

        private void SpawnExplosion(Vector3 impactPos)
        {
            ExplosionsSpawn.SpawnExplosion(impactPos, Pool);
        }
    }
}
