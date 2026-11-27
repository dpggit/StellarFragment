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

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StellarFragment
{
    public class GameView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasMenuObj; public GameObject CanvasMenuObj => _canvasMenuObj;
        [SerializeField] private TextMeshProUGUI _scoreText; public TextMeshProUGUI ScoreText => _scoreText;
        [SerializeField] private TextMeshProUGUI _waveLevelText; public TextMeshProUGUI WaveLevelText => _waveLevelText;
        [SerializeField] private GameObject _restartText; public GameObject RestartText => _restartText;
        [SerializeField] private GameObject _gameOver; public GameObject GameOver => _gameOver;
        [SerializeField] private Transform _livesContainer; public Transform LivesContainer => _livesContainer;
        [SerializeField] private AudioSource _gameMainMusic; public AudioSource GameMainMusic => _gameMainMusic;

        [SerializeField] private ScoreEventChannel _scoreEventChannel;

        private void Start()
        {
            _canvasMenuObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(Screen.width, Screen.height);
        }

        /// <summary>
        /// This method connects directly to the OnClick() event of the Menu button in the game.
        /// </summary>
        public void BackToMenu()
        {
            if (GameSessionManager.Instance != null)
            {
                GameSessionManager.Instance.OpenMenuAndPause();
            }
            else
            {
                Debug.LogError("GameSessionManager was not found");
            }
        }

        public void ResetGameUI()
        {
            Image[] livesImages = _livesContainer.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < livesImages.Length; i++)
            {
                livesImages[i].enabled = true;
            }
            _scoreText.text = GamePlayStateSO.Instance.Score.ToString();
            _gameOver.SetActive(false);
        }

        public void ActivateWaveLevelText(bool activate)
        {
            _waveLevelText.transform.parent.gameObject.SetActive(activate);
            if(activate) _waveLevelText.text = GamePlayStateSO.Instance.WaveLevel.ToString();
        }

        /// <summary>
        /// Method called when the settings menu button is pressed. Shows the start menu UI again.
        /// </summary>
        /// <param name="activate"></param>
        public void GoBackMenu(bool activate)
        {
            Time.timeScale = activate ? 0 : 1f;
            _canvasMenuObj.SetActive(activate);
            _gameMainMusic.enabled = !activate;
        }
    }
}
