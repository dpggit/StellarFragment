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
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StellarFragment
{
    [RequireComponent(typeof(PlayerManager))]
    // I split the player logic into different classes to follow SOLID principles.
    public class PlayerView : MonoBehaviour
    {
        [SerializeField] private AudioSource _shootAudio; public AudioSource ShootAudio => _shootAudio;
        private SpriteRenderer _spriteRenderer; public SpriteRenderer SpriteRenderer => _spriteRenderer;

        [SerializeField] private Transform _livesContainer;
        [SerializeField] private GameObject _canvasPlayerImagePrefab;
        [SerializeField] private GameObject _rocket;


        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            SetPlayerLivesInUI();
        }

        private void OnEnable()
        {
            PlayerDataSO.Instance.OnLivesChanged += LivesChanged;
        }

        private void OnDisable()
        {
            PlayerDataSO.Instance.OnLivesChanged -= LivesChanged;
        }

        private void SetPlayerLivesInUI()
        {
            for (int i = 0; i < PlayerDataSO.Instance.Lives; i++)
            {
                GameObject obj = Instantiate(_canvasPlayerImagePrefab, _livesContainer.transform);
                obj.transform.localPosition = Vector3.zero;
            }
        }

        private void LivesChanged(int actualLives)
        {
            UpdatePlayerLives();
        }

        private void UpdatePlayerLives()
        {
            Image[] livesImages = _livesContainer.GetComponentsInChildren<Image>();
            for (int i = 0; i < livesImages.Length; i++)
            {
                if (i >= PlayerDataSO.Instance.Lives) livesImages[i].enabled = false;
            }
        }

        public void ResetPlayerLives()
        {
            Image[] livesImages = _livesContainer.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < livesImages.Length; i++)
            {
                livesImages[i].enabled = true;
            }
        }

        public void ActivatePlayerView(bool enable)
        {
            _spriteRenderer.enabled = enable;
            ActivateRocket(enable);
        }

        public void ActivateRocket(bool activate)
        {
            _rocket.SetActive(activate);
        }
    }
}
