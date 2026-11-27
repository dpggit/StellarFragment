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
using UnityEngine;

namespace StellarFragment
{
    [CreateAssetMenu(fileName = "PlayerDataSO", menuName = "ScriptableObjects/PlayerData")]
    public class PlayerDataSO : ScriptableSingleton<PlayerDataSO>
    {
        [Header("Forcefield")]
        [Tooltip("How long forcefield will last once is activated")]
        [SerializeField] private float _forceFieldDuration = 5f; public float ForceFieldDuration => _forceFieldDuration;
        [Tooltip("How long will it take for the force field to be usable again after its last activation")]
        [SerializeField] private float _forceFieldDownTime = 5f; public float ForceFieldDownTime => _forceFieldDownTime;

        [Header("Movement")]
        [SerializeField] private float _speed = 5f; public float Speed => _speed;
        [Tooltip("Speed when moving in oposite direction from the actual direction")]
        [SerializeField] private float _speedTurnModifier = 2f; public float SpeedTurnModifier => _speedTurnModifier;
        [SerializeField] private float _rotSpeed = 15f; public float RotSpeed => _rotSpeed;

        [Header("Attack")]
        [SerializeField] private float _shootMaxDistance = 25f; public float ShootMaxDistance => _shootMaxDistance;
        [Tooltip("The speed of each bullet")]
        [SerializeField] private float _shootSpeed = 30f; public float ShootSpeed => _shootSpeed;
        [Tooltip("Can attack with X seconds of frequency, the lower the faster")]
        [SerializeField] private float _shootFrequency = 0.5f; public float ShootFrequency => _shootFrequency;
        [SerializeField] private int _shootDamage = 50; public int ShootDamage => _shootDamage;

        [Header("PlayerStats")]
        [SerializeField] private int _baseLives = 5; public int BaseLives => _baseLives;

        [Header("Other")]
        [Tooltip("When an object, like an asteroid or an alien, spawns at at least this distance from player in Viewport coordinates")]
        [SerializeField] private float _safeViewportDistAroundPlayer = 0.75f; public float SafeViewportDistAroundPlayer => _safeViewportDistAroundPlayer;
        [SerializeField] private float _playerDistanceFromCamera = 30f; public float PlayerDistanceFromCamera => _playerDistanceFromCamera;
        [Tooltip("When the player dies or there is a new level wave player is disabled and it takes this time to enable it again")]
        [SerializeField] private float _delayToEnablePlayer = 4f; public float DelayToEnablePlayer => _delayToEnablePlayer;

        public event Action<int> OnLivesChanged;

        private bool _newLevelIsReady = true; public bool NewLevelIsReady => _newLevelIsReady;

        public int Lives { get; set; }
        public Vector3 PlayerViewport { get; private set; }
        /// <summary>
        /// When there is a new level or game is over player is disabled and after some time enabled again
        /// </summary>
        public bool PlayerDisabled { get; set; }
        public bool PLayerInvulnerable { get; set; }
        public bool DetectActivity { get; set; }

        public void Reset()
        {
            Lives = BaseLives;
            PlayerViewport = Vector3.zero;
            PlayerDisabled = false;
            PLayerInvulnerable = false;
            DetectActivity = false;
        }

        // El Manager usar� esto una sola vez en el Start
        public void SetInitialViewport(Vector3 fixedPos)
        {
            PlayerViewport = fixedPos;
        }

        public void ModifyLives(int modifyAmount)
        {
            Lives += modifyAmount;
            if (Lives < 0) Lives = 0;
            OnLivesChanged?.Invoke(Lives);
        }

        public void ModifyNewLevelIsReady(bool isReady)
        {
            _newLevelIsReady = isReady;
        }

        /// <summary>
        /// Player is disabled when dies and enabled when is reacreated again. If it is disabled can't process logic.
        /// </summary>
        /// <param name="isDisabled"></param>
        public void ModifyPlayerDisabled(bool isDisabled)
        {
            PlayerDisabled = isDisabled;
        }

        public void ResetLives()
        {
            Lives = BaseLives;
            OnLivesChanged?.Invoke(Lives);
        }
    }
}
