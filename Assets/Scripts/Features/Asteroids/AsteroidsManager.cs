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
using System.Collections;
using System;

namespace StellarFragment
{
    public class AsteroidsManager : PoolManager<Asteroid>
    {
        [SerializeField] private AsteroidDataSO _asteroidsDataSO;

        private AsteroidsMovement _asteroidsMovement; public AsteroidsMovement AsteroidsMovement => _asteroidsMovement;
        private AsteroidsSpawn _asteroidsSpawn; public AsteroidsSpawn AsteroidsSpawn => _asteroidsSpawn;

        [SerializeField] private Transform _playerT;
        [SerializeField] private StartNewLevelEventChannel _startNewLevelEventChannel;

        public event Action OnStartNewLevel;

        private void Awake()
        {
            _asteroidsDataSO.Initialize();
            _asteroidsDataSO.Reset();
        }

        private void Start()
        {
            _asteroidsMovement = GetComponent<AsteroidsMovement>();
            _asteroidsSpawn = GetComponent<AsteroidsSpawn>();
            Pool = new GenericsPools<Asteroid>(
                prefab: _asteroidsDataSO.Prefab,
                poolInicial: _asteroidsDataSO.PoolNumberRange.x,
                poolMaximo: _asteroidsDataSO.PoolNumberRange.y,
                parent: transform,
                onGet: OnSpawned,        // Executed when you use .Get()
                onRelease: OnDespawned   // Executed when you use .Release()
            );
        }

        private void Update()
        {
            for (int i = 0; i < Pool.ActiveItems.Count; i++)
            {
                Pool.ActiveItems[i].ObjVisibility.CheckVisibility();
            }
        }

        //Start a new pool of active asteroids in the game
        public void StartPool()
        {
            for (int i = 0; i < AsteroidDataSO.Instance.ActualSpawnNumber; i++)
            {
                Asteroid asteroid = _asteroidsSpawn.SpawnAsteroid(Utils.RandomPosOnScreen(_playerT), Pool, null);
                if (asteroid != null) _asteroidsMovement.MoveAsteroid(asteroid);
            }
        }

        public void DespawnAsteroids()
        {
            //Need an inverse for because otherwise won't remove correctly all asteroids
            //i.e. Removes 0 position and 1 position will become 0 position
            //but the for loop will go to 1 position not removing the 1 position that was moved to 0 position
            for (int i = Pool.ActiveItems.Count - 1; i >= 0; i--)
            {
                AsteroidsSpawn.DespawnAsteroid(Pool, Pool.ActiveItems[i]);
            }
        }

        protected override void HandleDeath(Asteroid deadAsteroid)
        {
            if (!GamePlayStateSO.Instance.GameIsOver)
            {
                //Only spawn more asteroids in case the asteroid destroyed has certain size
                if (deadAsteroid.transform.localScale.x > 0.5f)
                {
                    for (int i = 0; i < _asteroidsDataSO.Subdivisions; i++)
                    {
                        Asteroid asteroid = _asteroidsSpawn.SpawnAsteroid(Utils.RandomPosOnScreen(_playerT), Pool, deadAsteroid);
                        if (asteroid != null) _asteroidsMovement.MoveAsteroid(asteroid);
                    }
                }
                base.HandleDeath(deadAsteroid);
                if (Pool.ActiveItems.Count == 0)
                {
                    //Broadcast the event that a new level must be started as there are not any asteroids left. This event is used in GAmeSceneService
                    _startNewLevelEventChannel?.RaiseEvent();
                }
            }
            else base.HandleDeath(deadAsteroid);
        }
    }
}
