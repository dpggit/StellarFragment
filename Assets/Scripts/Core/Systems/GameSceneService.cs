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
using UnityEngine.Playables;
using System.Collections;
using UnityEngine.UI;
using System;

namespace StellarFragment
{
    /// <summary>
    /// Instead of creating a partial class for the GameManager, I created this class to handle the game restart.
    /// </summary>
    public class GameSceneService : MonoBehaviour
    {
        [Tooltip("Global event channel used to broadcast that the new level has started in other scripts without using bidirectional coupled references")]
        [SerializeField] private StartNewLevelEventChannel _startNewLevelEventChannel;
        [Tooltip("Global event channel used to broadcast that the new level is ready in other scripts without using coupled references")]
        [SerializeField] private NewLevelReadyEventChannel _newLevelReadyEventChannel;
        
        private GameManager _gameManager;
        //private bool _newLevelStarted;

        private IEnumerator Start()
        {
            _gameManager = GetComponent<GameManager>();
            yield return null;
            StartNewGame();
        }

        private void OnEnable()
        {
            _startNewLevelEventChannel.OnStartNewLevel += StartNewLevel;

        }

        private void OnDisable()
        {
            _startNewLevelEventChannel.OnStartNewLevel -= StartNewLevel;
        }

        /// <summary>
        /// his function is called from GameManager when the player's lives are zero
        /// </summary>
        /// <returns></returns>
        public IEnumerator WaitForRestartGame()
        {
            GamePlayStateSO.Instance.GameIsOver = true;
            //I activate the GameOver UI, once is activated the user just need to press the screen to restart game
            _gameManager.GameView.GameOver.SetActive(true);
            _gameManager.PlayerManager.PlayerSpawn.DisablePlayerInmediately();
            yield return new WaitForSeconds(GamePlayStateSO.Instance.TimeDelayToRestartGame);
            _gameManager.GameView.RestartText.SetActive(true);
        }

        /// <summary>
        /// Check if game is over once lose all the lives and touching/clicking the screen will make it restart
        /// </summary>
        public void CheckGameRestart()
        {
            if (_gameManager.GameView.GameOver.activeInHierarchy)
            {
                if (_gameManager.GameView.RestartText.activeInHierarchy)
                {
                    _gameManager.GameView.RestartText.SetActive(false);
                    RestartGame();
                }
            }
        }

        private void StartNewGame()
        {
            //Despawns asteroids
            _gameManager.AsteroidsManager.DespawnAsteroids();
            //Gameplay state data reset
            GamePlayStateSO.Instance.Reset();
            //Asteroids data reset
            AsteroidDataSO.Instance.Reset();
            //UI reset
            _gameManager.GameView.ResetGameUI();
            //Player reset
            PlayerDataSO.Instance.ResetLives();
            _gameManager.PlayerManager.PlayerMovement.ResetMovement();
            GamePlayStateSO.Instance.GameIsOver = false;
            StartNewLevel();
        }

        //GameOver, restart game
        public void RestartGame()
        {
            StartNewGame();
        }

        /// <summary>
        /// OnStartNewLevel invokes this method to start a new wave level after player has destroyed all asteroids in that level
        /// </summary>
        public void StartNewLevel()
        {
            //if (_newLevelStarted) return;
            _gameManager.PlayerManager.PlayerMovement.ResetMovement();
            //Increase wave level and show new wave level text for three seconds
            if(GamePlayStateSO.Instance.WaveLevel > 0) AsteroidDataSO.Instance.ChangeSpawnNumber();
            GamePlayStateSO.Instance.WaveLevel++;
            _gameManager.GameView.ActivateWaveLevelText(true);
            _gameManager.AliensManager.DespawnAliens();
            _gameManager.ShootsManager.DespawnShoots();
            StartCoroutine(ResetPlayerAndStartNewLevel());
        }

        /// <summary>
        /// Reset player and after this coroutine has finished load the coroutine to start the new level
        /// </summary>
        /// <returns></returns>
        private IEnumerator ResetPlayerAndStartNewLevel()
        {
            Coroutine co = StartCoroutine(_gameManager.PlayerManager.PlayerSpawn.ResetPlayer());
            yield return co;
            DelayStartNewLevel();
        }

        private void DelayStartNewLevel()
        {
            _gameManager.GameView.ActivateWaveLevelText(false);
            _gameManager.AsteroidsManager.StartPool();
            //_newLevelStarted = false;
            _newLevelReadyEventChannel.RaiseEvent(GamePlayStateSO.Instance.WaveLevel);
        }
    }
}
