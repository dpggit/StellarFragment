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
using UnityEngine.SceneManagement;

namespace StellarFragment
{
    public class GameSessionManager : MonoBehaviour
    {
        [Tooltip("The scene index of the scene where the player can be played")]
        [SerializeField] private int _originalGameplayIndex = 1;

        public int CurrentGameplayIndex { get; private set; } = 1;

        [SerializeField] private GameObject _menuCanvas;
        [SerializeField] private GameObject _cam;

        private bool _isGameplayLoaded = false;

        public static GameSessionManager Instance { get; private set; }

        private void Awake()
        {
            //We create a singleton to have global access
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void OnDestroy()
        {
            // To avoid getting a missing reference in case it is destroyed but some script still uses it
            // Check that it is this instance the one that is set to null and not the old one
            if (Instance == this)
            {
                // A static variable need to set the value to null in case you don't use it anymore
                Instance = null;
            }
        }

        /// <summary>
        /// Load the gameplay scene if I am in the menu scene and If i am already in the gameplay scene deactivate the menu canvas to show the gameplay scene
        /// </summary>
        public void StartGameplay()
        {
            if (!_isGameplayLoaded)
            {
                if (SceneManager.GetActiveScene().buildIndex == 0)
                {
                    SceneManager.LoadScene(CurrentGameplayIndex, LoadSceneMode.Additive);
                    // Nos suscribimos al evento para activar la escena de f�sicas al terminar la carga
                    SceneManager.sceneLoaded += OnGameplaySceneLoaded;
                }
            }
            else ActivateMenu(false);
        }

        /// <summary>
        /// Freezes the game and displays the menu.
        /// </summary>
        public void OpenMenuAndPause()
        {
            if (_isGameplayLoaded)
            {
                ActivateMenu(true);
            }
        }

        /// <summary>
        /// Remove the menu and unfreeze the game.
        /// </summary>
        public void ResumeGameplay()
        {
            if (_isGameplayLoaded)
            {
                ActivateMenu(false);
            }
        }

        /// <summary>
        /// Clear the entire old save file from memory and create a new one from scratch in case the player wants to do so
        /// </summary>
        public void RestartGameplay()
        {
            if (_isGameplayLoaded)
            {
                // Unload the old scene
                SceneManager.UnloadSceneAsync(CurrentGameplayIndex).completed += (operation) =>
                {
                    // Load the new scene when finished to unload the old one
                    SceneManager.LoadScene(_originalGameplayIndex, LoadSceneMode.Additive);
                    SceneManager.sceneLoaded += OnGameplaySceneLoaded;
                };
            }
        }

        private void OnGameplaySceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.buildIndex == _originalGameplayIndex)
            {
                ActivateMenu(false);
                _isGameplayLoaded = true;
                SceneManager.SetActiveScene(scene);
                CurrentGameplayIndex = _originalGameplayIndex;
                SceneManager.sceneLoaded -= OnGameplaySceneLoaded;
            }
        }

        private void ActivateMenu(bool activate)
        {
            _menuCanvas.SetActive(activate);
            if(!activate) _cam.SetActive(activate);
            Time.timeScale = activate?0:1f;
        }
    }
}
