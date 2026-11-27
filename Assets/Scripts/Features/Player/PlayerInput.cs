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
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace StellarFragment
{
    // I split the player logic into different classes to follow SOLID principles.
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset InputActions;

        //X rotation, Y movement forward
        public Vector2 MovementDirection { get; set; }

        public event Action OnFirePressed;
        public event Action OnForcefieldActivated;

        private InputAction fireAction;
        private InputAction forcefieldAction;
        private InputAction gamepadAction;
        private InputAction moveAction;

        private void OnEnable()
        {
            //One touch
            fireAction = InputActions.FindAction("Fire");
            forcefieldAction = InputActions.FindAction("Forcefield");
            moveAction = InputActions.FindAction("Move");

            moveAction.performed += OnMove;
            moveAction.canceled += OnStop;
            fireAction.performed += CheckFire;
            forcefieldAction.performed += CheckForceField;

            InputActions.FindActionMap("Player").Enable();
        }

        private void OnDisable()
        {
            InputActions.FindActionMap("Player").Disable();
            moveAction.performed -= OnMove;
            moveAction.canceled -= OnStop;
            fireAction.performed -= CheckFire;
            forcefieldAction.performed -= CheckForceField;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementDirection = context.ReadValue<Vector2>();
        }

        public void OnStop(InputAction.CallbackContext context)
        {
            MovementDirection = Vector2.zero;
        }

        public void CheckFire(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                //When game is over can restart game even if press over an UI
                if (EventSystem.current.IsPointerOverGameObject() && !GamePlayStateSO.Instance.GameIsOver)
                {
                    return;
                }
                //This is used in mobile platforms when the game is over to restart game. If it is not mobile it can be used at anytime so that player attacks
                if ((Application.isMobilePlatform && GamePlayStateSO.Instance.GameIsOver) || !Application.isMobilePlatform)
                {
                    OnFirePressed?.Invoke();
                }
            }
        }

        public void CheckForceField(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnForcefieldActivated?.Invoke();
            }
        }
    }
}
