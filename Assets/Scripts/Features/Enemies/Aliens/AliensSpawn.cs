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

using System;
using System.Collections.Generic;
using UnityEngine;

namespace StellarFragment
{
    public class AliensSpawn : MonoBehaviour
    {
        private float _lastTimeAppeared;

        private AliensManager _aliensManager;

        void Start()
        {
            _aliensManager = GetComponent<AliensManager>();
        }

        /// <summary>
        /// Random alien spawn in a safe place around the player
        /// </summary>
        /// <param name="aliensPool"></param>
        /// <param name="_playerManager"></param>
        /// <param name="activeAliens"></param>
        /// <param name="waveLevelModifier"></param>
        public Alien CheckIfSpawnAlien(GenericsPools<Alien> aliensPool, Transform playerT, IReadOnlyList<Alien> activeAliens, float waveLevelModifier)
        {
            if (Time.time > _lastTimeAppeared + AlienDataSO.Instance.SpawnDelay)
            {
                _lastTimeAppeared = Time.time;
                //Every X seconds check if an alien will spawn
                if (UnityEngine.Random.value > AlienDataSO.Instance.BaseChanceToFailToSpawn - waveLevelModifier)
                {
                    Vector3 randPos = Utils.RandomPosOnScreen(playerT);
                    randPos = new Vector3(randPos.x, playerT.position.y, randPos.y);
                    float distToPlayer = (randPos - playerT.position).sqrMagnitude;
                    //If the alien spawns far enough there spawns normally
                    if (distToPlayer > AlienDataSO.Instance.MinSqrDistFromPlayerWhenSpawns)
                    {
                        randPos = Utils.RandomPosOnScreen(playerT);
                    }
                    //If the alien spawns close enough to the player spawns around the player to a certain distance
                    else
                    {
                        Vector2 direccionAleatoria = UnityEngine.Random.insideUnitCircle.normalized;
                        randPos = playerT.position + (Vector3)(direccionAleatoria * Mathf.Sqrt(AlienDataSO.Instance.MinSqrDistFromPlayerWhenSpawns));
                    }
                    return SpawnAlien(randPos, aliensPool);
                }
            }
            return null;
        }

        public Alien SpawnAlien(Vector3 posicion, GenericsPools<Alien> aliensPool)
        {
            Alien alien = aliensPool.Get();
            alien.transform.position = posicion;
            alien.AlienData.Direction = Utils.GetRandom2DDirection();
            return alien;
        }

        public void DespawnAlien(GenericsPools<Alien> aliensPool, Alien alien)
        {
            aliensPool.Release(alien);
        }
    }
}
