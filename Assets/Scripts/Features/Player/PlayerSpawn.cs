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
using UnityEngine.InputSystem;

namespace StellarFragment
{
    [RequireComponent(typeof(PlayerManager))]
    // I split the player logic into different classes to follow SOLID principles.
    public class PlayerSpawn : MonoBehaviour
    {
        [SerializeField] private float delayToEnablePlayer = 3f;

        private PlayerManager _playerManager;

        private void Awake()
        {
            _playerManager = GetComponent<PlayerManager>();
        }

        private void Start()
        {
            PlayerDataSO.Instance.OnLivesChanged += PlayerLivesChanged;
        }

        private void OnDestroy()
        {
            PlayerDataSO.Instance.OnLivesChanged -= PlayerLivesChanged;
        }

        private void PlayerLivesChanged(int actualLives)
        {
            //If you lose a life but still have more left, the game simply restarts
            if (actualLives > 0)
            {
                StartCoroutine(ResetPlayer());
            }
            else
            {
                //We take player out of screen to make it dissapear in case it has zero lives
                transform.position = Vector3.one * 1000f;
            }
        }

        public void DisablePlayerInmediately()
        {
            PlayerDataSO.Instance.ModifyPlayerDisabled(true);
            _playerManager.PlayerForcefield.ModifyForcefield(false);
            _playerManager.PlayerView.ActivatePlayerView(false);
            _playerManager.PlayerMovement.ResetMovement();
            _playerManager.PlayerInteractions.ModifyCollider(false);
        }

        public void EnablePlayerInmediately()
        {
            PlayerDataSO.Instance.ModifyPlayerDisabled(false);
            _playerManager.PlayerView.ActivatePlayerView(true);
            _playerManager.PlayerInteractions.ModifyCollider(true);
            //_playerManager.PlayerMovement.ResetMovement();
            StartCoroutine(_playerManager.PlayerForcefield.Invulnerable());
        }

        /// <summary>
        /// Disable the player properly and enable some time later
        /// </summary>
        public IEnumerator ResetPlayer()
        {
            DisablePlayerInmediately();
            yield return new WaitForSeconds(PlayerDataSO.Instance.DelayToEnablePlayer);
            EnablePlayerInmediately();
        }
    }
}
