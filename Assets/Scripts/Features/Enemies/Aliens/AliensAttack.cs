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

using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace StellarFragment
{
    public class AliensAttack : MonoBehaviour
    {
        [Tooltip("Broadcasts the alien's shooting requests (position and direction) to the global ShootsManager without tight code coupling, making scripts don't depend directly on each other")]
        [SerializeField] private ShootEventChannel _shootEventChannel;

        [Tooltip("The offset distance where the projectile will spawn, preventing self-collision")]
        [SerializeField] private float _projectileSpawnOffset = 5f;

        [Tooltip("The magnitude by which the alien's shot can deviate")]
        [SerializeField] private float _maxMissOffsetMagnitude = 10f;

        private float _lastTimeShooted;

        private void Start()
        {
            _lastTimeShooted = Time.time;
        }

        /// <summary>
        /// Alien can attack randomly to the player when there is a player in the scene
        /// </summary>
        /// <param name="s"></param>
        /// <param name="_playerManager"></param>
        public void Attack(Alien s, Transform _playerT)
        {
            if(s.AlienData.CanAttack && !PlayerDataSO.Instance.PlayerDisabled)
            {
                if (Time.time > _lastTimeShooted + AlienDataSO.Instance.ShootingFrequency)
                {
                    bool isEnemyShoot = true;
                    //The attack is successful
                    if (Random.value > AlienDataSO.Instance.ChanceToFailTargetPlayer)
                    {
                        Vector3 shootDirection = (_playerT.position - s.transform.position).normalized;
                        Vector3 spawnPosition = s.transform.position + shootDirection * _projectileSpawnOffset;
                        _shootEventChannel.RaiseEvent(isEnemyShoot, AlienDataSO.Instance.BaseDamage, AlienDataSO.Instance.ShootSpeed, AlienDataSO.Instance.ShootMaxDistance, spawnPosition, shootDirection);
                    }
                    //The attack fails and attacks randomly
                    else
                    {
                        Vector2 randomTarget = Random.insideUnitCircle;
                        // Get the offset modifier for the missed shot using the configuration variable
                        Vector3 missOffset = new Vector3(randomTarget.x, 0, randomTarget.y) * _maxMissOffsetMagnitude;
                        Vector3 targetPositionWithOffset = _playerT.position + missOffset;
                        // Calculate the final inaccurate shooting direction toward the player
                        Vector3 shootDirection = (targetPositionWithOffset - s.transform.position).normalized;
                        Vector3 spawnPosition = s.transform.position + shootDirection * _projectileSpawnOffset;
                        _shootEventChannel.RaiseEvent(isEnemyShoot, AlienDataSO.Instance.BaseDamage, AlienDataSO.Instance.ShootSpeed, AlienDataSO.Instance.ShootMaxDistance, spawnPosition, shootDirection);
                    }
                    _lastTimeShooted = Time.time;
                }
            }
        }
    }
}
