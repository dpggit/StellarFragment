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

namespace StellarFragment
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private CameraManager _cameraManager; public CameraManager CameraManager => _cameraManager;
        [SerializeField] private PlayerManager _playerManager; public PlayerManager PlayerManager => _playerManager;
        [SerializeField] private AsteroidsManager _asteroidsManager; public AsteroidsManager AsteroidsManager => _asteroidsManager;
        [SerializeField] private AliensManager _aliensManager; public AliensManager AliensManager => _aliensManager;
        [SerializeField] private ShootsManager _shootsManager; public ShootsManager ShootsManager => _shootsManager;

        [SerializeField] private GamePlayStateSO _gamePlayStateSO;

        public GameView GameView { get; set; }
        public GameSceneService GameSceneService { get; set; }
        public GameAppService GameAppService { get; set; }

        [SerializeField] private ScoreEventChannel _scoreEventChannel;

        private void Awake()
        {
            _gamePlayStateSO.Initialize();
            _gamePlayStateSO.Reset();
        }

        private void Start()
        {
            GameView = GetComponent<GameView>();
            GameSceneService = GetComponent<GameSceneService>();
            GameAppService = GetComponent<GameAppService>();

            _playerManager.PlayerInput.OnFirePressed += CheckGameIfGameRestarts;
            PlayerDataSO.Instance.OnLivesChanged += PlayerLivesChanged;
            _scoreEventChannel.OnTargetLifeChanged += UpdateGameScore;
        }

        private void OnDestroy()
        {
            _playerManager.PlayerInput.OnFirePressed += CheckGameIfGameRestarts;
            PlayerDataSO.Instance.OnLivesChanged -= PlayerLivesChanged;
            _scoreEventChannel.OnTargetLifeChanged -= UpdateGameScore;
        }

        private void CheckGameIfGameRestarts()
        {
            GameSceneService.CheckGameRestart();
        }

        private void UpdateGameScore(float actualLife, IScoreable scoreableType)
        {
            if (actualLife <= 0)
            {
                switch (scoreableType)
                {
                    case AsteroidData asteroid:
                        GamePlayStateSO.Instance.Score += GamePlayStateSO.Instance.PointsPerAsteroidShoot;
                        break;
                    case AlienData alien:
                        GamePlayStateSO.Instance.Score += GamePlayStateSO.Instance.PointsPerAlienShoot;
                        break;
                }
            }
            GameView.ScoreText.text = GamePlayStateSO.Instance.Score.ToString();
        }

        private void PlayerLivesChanged(int actualLives)
        {
            //If player has no lives left restart game and stats
            if (PlayerDataSO.Instance.Lives == 0)
            {
                StartCoroutine(GameSceneService.WaitForRestartGame());
            }
        }
    }
}
