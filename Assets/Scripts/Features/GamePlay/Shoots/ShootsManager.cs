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



using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StellarFragment
{
    public class ShootsManager : PoolManager<Shoot>
    {
        [SerializeField] private ShootDataSO _shootsDataSO;

        [Tooltip("Broadcasts the shooting requests (position and direction) to the global ShootsManager without tight code coupling, making scripts don't depend directly on each other")]
        [SerializeField] private ShootEventChannel _shootEventChannel;

        public ShootsMovement ShootsMovement { get; set; }
        public ShootsSpawn ShootsSpawn { get; set; }

        private void Start()
        {
            ShootsMovement = GetComponent<ShootsMovement>();
            ShootsSpawn = GetComponent<ShootsSpawn>();
            Pool = new GenericsPools<Shoot>(
                prefab: _shootsDataSO.Prefab,
                poolInicial: _shootsDataSO.SpawnNumberRange.x,
                poolMaximo: _shootsDataSO.SpawnNumberRange.y,
                parent: transform,
                onGet: OnSpawned,        // Executed when you use .Get()
                onRelease: OnDespawned   // Executed when you use .Release()
            );
        }

        private void OnEnable()
        {
            _shootEventChannel.OnShootRequested += ShootRequest;
        }

        private void OnDisable()
        {
            _shootEventChannel.OnShootRequested -= ShootRequest;
        }

        //This method activates a new shoot in the pool and gives the values it has
        private void ShootRequest(bool isEnemyShoot, float damage, float speed, float maxDistance, Vector3 position, Vector3 direction)
        {
            ShootsSpawn.SpawnShoot(isEnemyShoot, damage, speed, maxDistance, position, direction, Pool);
        }

        private void FixedUpdate()
        {
            for (int i = 0; i < Pool.ActiveItems.Count; i++)
            {
                ShootsMovement.MoveShoot(Pool.ActiveItems[i], Pool);
            }
        }

        private void Update()
        {
            for (int i = 0; i < Pool.ActiveItems.Count; i++)
            {
                Pool.ActiveItems[i].ObjVisibility.CheckVisibility();
            }
        }

        public void DespawnShoots()
        {
            //Need an inverse for because otherwise won't remove correctly all shoots
            //i.e. Removes 0 position and 1 position will become 0 position
            //but the for loop will go to 1 position not removing the 1 position that was moved to 0 position
            for (int i = Pool.ActiveItems.Count - 1; i >= 0; i--)
            {
                ShootsSpawn.DespawnShoot(Pool, Pool.ActiveItems[i]);
            }
        }
    }
}
