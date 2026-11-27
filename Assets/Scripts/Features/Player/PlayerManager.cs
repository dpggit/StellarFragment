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
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;
using UnityEditor;

namespace StellarFragment
{
    public class PlayerManager : MonoBehaviour, IDamageable
    {
        public PlayerInput PlayerInput { get; set; }
        public PlayerMovement PlayerMovement { get; set; }
        public PlayerForceField PlayerForcefield { get; set; }
        public PlayerView PlayerView { get; set; }
        public PlayerSpawn PlayerSpawn { get; set; }
        public PlayerInteractions PlayerInteractions { get; set; }
        public Rigidbody2D Rb { get; set; }

        [SerializeField] private PlayerDataSO _playerData;

        [SerializeField] private StartNewLevelEventChannel _startNewLevelEventChannel;
        [SerializeField] private NewLevelReadyEventChannel _newLevelReadyEventChannel;

        public CheckObjectVisibility ObjVisibility { get; set; }

        private void Awake()
        {
            _playerData.Initialize();
            _playerData.Reset();

            PlayerInput = GetComponent<PlayerInput>();
            PlayerMovement = GetComponent<PlayerMovement>();
            PlayerForcefield = GetComponent<PlayerForceField>();
            PlayerView = GetComponent<PlayerView>();
            PlayerSpawn = GetComponent<PlayerSpawn>();
            PlayerInteractions = GetComponent<PlayerInteractions>();
            Rb = GetComponent<Rigidbody2D>();
            ObjVisibility = GetComponent<CheckObjectVisibility>();
            Initialize();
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

        private void HandleNewLevel() => PlayerDataSO.Instance.ModifyNewLevelIsReady(false);
        //When the new level wave is ready 
        private void HandleNewLevelReady(int waveLevel) => PlayerDataSO.Instance.ModifyNewLevelIsReady(true);

        public void Initialize()
        {
            PlayerDataSO.Instance.SetInitialViewport(CameraManager.Instance.MainCamera.WorldToViewportPoint(transform.position));
            PlayerMovement.SetInitialPosition();
        }

        private void FixedUpdate()
        {
            if (PlayerDataSO.Instance.Lives > 0 && PlayerDataSO.Instance.NewLevelIsReady && !PlayerDataSO.Instance.PlayerDisabled)
            {
                PlayerMovement.MoveShip();
            }
        }

        private void Update()
        {
            if (PlayerDataSO.Instance.Lives > 0 && PlayerDataSO.Instance.NewLevelIsReady && !PlayerDataSO.Instance.PlayerDisabled)
            {
                PlayerView.ActivateRocket(PlayerInput.MovementDirection.y > 0);
                ObjVisibility.CheckVisibility();
            }
        }

        /// <summary>
        /// The damage is take one live of serveral lives the player has
        /// </summary>
        /// <param name="damage"></param>
        public void TakeDamage(float damage)
        {
            if (!PlayerDataSO.Instance.PLayerInvulnerable)
            {
                PlayerDataSO.Instance.ModifyLives((int)damage);
            }
        }
    }
}

