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

namespace StellarFragment
{
    [RequireComponent(typeof(PlayerManager))]
    // I split the player logic into different classes to follow SOLID principles.
    public class PlayerMovement : MonoBehaviour
    {
        public Vector3 StartingPos { get; set; }
        public Quaternion StartingRot { get; set; }
        public Quaternion TargetRot { get; set; }

        private PlayerManager _playerManager;

        private void Awake()
        {
            _playerManager = GetComponent<PlayerManager>();
        }

        public void SetInitialPosition()
        {
            transform.position = CameraManager.Instance.transform.position + CameraManager.Instance.transform.forward * PlayerDataSO.Instance.PlayerDistanceFromCamera;
            StartingPos = transform.position;
            StartingRot = transform.rotation;
        }

        public void SetMoveX(float dir)
        {
            _playerManager.PlayerInput.MovementDirection = new Vector2(dir, 0);
        }

        public void SetMoveY(float dir)
        {
            _playerManager.PlayerInput.MovementDirection = new Vector2(0, dir);
        }

        public void ResetMovement()
        {
            transform.position = StartingPos;
            transform.rotation = StartingRot;
            _playerManager.PlayerInput.MovementDirection = Vector2.zero;
            TargetRot = new Quaternion(0, 0, 0, 0);
            _playerManager.Rb.linearVelocity = Vector3.zero;
        }

        public void MoveShip()
        {
            float rotationInput = _playerManager.PlayerInput.MovementDirection.x;
            float rotationAmount = rotationInput * -PlayerDataSO.Instance.RotSpeed * Time.fixedDeltaTime;
            float newZRotation = _playerManager.Rb.rotation + rotationAmount;
            _playerManager.Rb.MoveRotation(newZRotation);
            if (_playerManager.Rb.linearVelocity.sqrMagnitude > 0)
            {
                if (Vector3.Dot(transform.up, _playerManager.Rb.linearVelocity.normalized) < -0.6f)
                {
                    _playerManager.Rb.AddForce(transform.up * Mathf.Max(0, _playerManager.PlayerInput.MovementDirection.y) * PlayerDataSO.Instance.Speed * PlayerDataSO.Instance.SpeedTurnModifier);
                }
                else _playerManager.Rb.AddForce(transform.up * Mathf.Max(0, _playerManager.PlayerInput.MovementDirection.y) * PlayerDataSO.Instance.Speed);
            }
            else _playerManager.Rb.AddForce(transform.up * Mathf.Max(0, _playerManager.PlayerInput.MovementDirection.y) * PlayerDataSO.Instance.Speed);            
        }
    }
}

