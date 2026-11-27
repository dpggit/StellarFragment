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

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace StellarFragment
{
    public class AliensManager : PoolManager<Alien>
    {
        [SerializeField] private AlienDataSO _aliensDataDataSO;

        [SerializeField] private Transform _playerT;

        public AliensMovement AliensMovement { get; set; }
        public AliensAttack AliensAttack { get; set; }
        public AliensSpawn AliensSpawn { get; set; }

        [Tooltip("Global event channel used to broadcast that the new level has started in other scripts without using bidirectional coupled references")]
        [SerializeField] private StartNewLevelEventChannel _startNewLevelEventChannel;
        [Tooltip("Global event channel used to broadcast that the new level is ready in other scripts without using coupled references")]
        [SerializeField] private NewLevelReadyEventChannel _newLevelReadyEventChannel;

        private bool _newLevelIsReady; public bool NewLevelIsReady => _newLevelIsReady;
        private float _waveLevelModifier;

        private void Awake()
        {
            _aliensDataDataSO.Initialize();
        }

        private void Start()
        {
            AliensMovement = GetComponent<AliensMovement>();
            AliensAttack = GetComponent<AliensAttack>();
            AliensSpawn = GetComponent<AliensSpawn>();
            Pool = new GenericsPools<Alien>(
                prefab: _aliensDataDataSO.Prefab,
                poolInicial: _aliensDataDataSO.PoolNumberRange.x,
                poolMaximo: _aliensDataDataSO.PoolNumberRange.y,
                parent: transform,
                onGet: OnSpawned,        // Executed when you use .Get()
                onRelease: OnDespawned   // Executed when you use .Release()
            );
        }

        private void OnEnable()
        {
            _startNewLevelEventChannel.OnStartNewLevel += HandleNewLevel;
            _newLevelReadyEventChannel.OnNewLevelReady += HandleNewLevelReady;
        }

        private void OnDisable()
        {
            _startNewLevelEventChannel.OnStartNewLevel -= HandleNewLevel;
            _newLevelReadyEventChannel.OnNewLevelReady -= HandleNewLevelReady;
        }

        private void HandleNewLevel() => _newLevelIsReady = false;
        //When the new level wave is ready 
        private void HandleNewLevelReady(int waveLevel)
        {
            _newLevelIsReady = true;
        }

        private void FixedUpdate()
        {
            for (int i = 0; i < Pool.ActiveItems.Count; i++)
            {
                AliensMovement.Move(Pool.ActiveItems[i]);
            }
        }

        private void Update()
        {
            if (!_newLevelIsReady) return;
            for (int i = 0; i < Pool.ActiveItems.Count; i++)
            {
                AliensAttack.Attack(Pool.ActiveItems[i], _playerT);
                Pool.ActiveItems[i].ObjVisibility.CheckVisibility();
            }
            Alien alien = AliensSpawn.CheckIfSpawnAlien(Pool, _playerT, Pool.ActiveItems, _waveLevelModifier);
            if (alien != null) AliensMovement.Move(alien);
        }

        public void DespawnAliens()
        {
            //Need an inverse for because otherwise won't remove correctly all aliens
            //i.e. Removes 0 position and 1 position will become 0 position
            //but the for loop will go to 1 position not removing the 1 position that was moved to 0 position
            for (int i = Pool.ActiveItems.Count - 1; i >= 0; i--)
            {
                AliensSpawn.DespawnAlien(Pool, Pool.ActiveItems[i]);
            }
        }
    }
}
