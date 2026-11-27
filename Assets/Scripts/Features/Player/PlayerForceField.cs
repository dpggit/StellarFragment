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
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace StellarFragment
{
    [RequireComponent(typeof(PlayerManager))]
    // I split the player logic into different classes to follow SOLID principles.
    public class PlayerForceField : MonoBehaviour
    {
        [SerializeField] private GameObject _forceField;

        public event Action OnForceFieldDeactivated;

        private PlayerManager _playerManager;
        private float _lastTimeActivated;
        private bool _firstTimeActive = true;

        //You should use OnEnable and OnDisable or Start and OnDestroy because if you put it in Start and the object is deactivated,
        //the events would be stopped, but then when you reactivate it, since Start only executes once,
        //it wouldn't reactivate the events. That's why I put it in OnDestroy so that they are only deactivated if the object is destroyed
        //and not when it is deactivated.
        private void Start()
        {
            _playerManager = GetComponent<PlayerManager>();
            _playerManager.PlayerInput.OnForcefieldActivated += ActivateForcefield;
        }

        private void OnDestroy()
        {
            _playerManager.PlayerInput.OnForcefieldActivated -= ActivateForcefield;
        }

        public void ActivateForcefield()
        {
            if ((PlayerDataSO.Instance.NewLevelIsReady && !PlayerDataSO.Instance.PlayerDisabled) && ( 
                (!PlayerDataSO.Instance.PLayerInvulnerable
                && Time.time > _lastTimeActivated + PlayerDataSO.Instance.ForceFieldDownTime)))
            {
                _firstTimeActive = false;
                StartCoroutine(Invulnerable());
            }
        }

        /// <summary>
        /// Makes the player invulnerable for some time
        /// </summary>
        /// <returns></returns>
        public IEnumerator Invulnerable()
        {
            ModifyForcefield(true);
            yield return new WaitForSeconds(PlayerDataSO.Instance.ForceFieldDuration);
            _lastTimeActivated = Time.time;
            ModifyForcefield(false);
            OnForceFieldDeactivated.Invoke();
        }

        public void ModifyForcefield(bool isForcefieldEnabled)
        {
            _forceField.SetActive(isForcefieldEnabled);
            PlayerDataSO.Instance.PLayerInvulnerable = isForcefieldEnabled;
        }
    }
}
