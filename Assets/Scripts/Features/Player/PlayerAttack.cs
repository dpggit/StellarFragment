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
    [RequireComponent(typeof(PlayerManager))]
    // I split the player logic into different classes to follow SOLID principles.
    public class PlayerAttack : MonoBehaviour
    {
        [Tooltip("Broadcasts the player's shooting requests (position and direction) to the global ShootsManager without tight code coupling, making scripts don't depend directly on each other")]
        [SerializeField] private ShootEventChannel _shootEventChannel;

        [SerializeField] private Transform shootingPoint;

        private PlayerManager _playerManager;

        private float lastTimeShoot;

        private void Start()
        {
            _playerManager = GetComponent<PlayerManager>();
            _playerManager.PlayerInput.OnFirePressed += Shoot;
        }

        private void OnDestroy()
        {
            _playerManager.PlayerInput.OnFirePressed -= Shoot;
        }

        public void Shoot()
        {
            if (PlayerDataSO.Instance.Lives > 0 && !PlayerDataSO.Instance.PlayerDisabled && PlayerDataSO.Instance.NewLevelIsReady)
            {
                if (Time.time > lastTimeShoot + PlayerDataSO.Instance.ShootFrequency)
                {
                    lastTimeShoot = Time.time;
                    bool isEnemyShoot = false;
                    Vector3 attackPos = shootingPoint.position;
                    Vector3 attackDir = transform.up;
                    float damage = PlayerDataSO.Instance.ShootDamage;
                    float speed = PlayerDataSO.Instance.ShootSpeed;
                    float maxDistance = PlayerDataSO.Instance.ShootMaxDistance;
                    _shootEventChannel.RaiseEvent(isEnemyShoot, damage, speed, maxDistance, attackPos, attackDir);
                }
            }
        }
    }
}
