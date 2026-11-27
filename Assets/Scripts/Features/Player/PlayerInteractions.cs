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
    public class PlayerInteractions : MonoBehaviour, ICollidable
    {
        [SerializeField] private ExplosionEventChannel _explosionEventChannel;

        private PolygonCollider2D _collider;

        private int _objectsColliding;
        private PlayerManager _playerManager;

        private void Start()
        {
            _collider = GetComponent<PolygonCollider2D>();
            _playerManager = GetComponent<PlayerManager>();
            _playerManager.PlayerForcefield.OnForceFieldDeactivated += CheckCollision;
        }

        private void OnDestroy()
        {
            _playerManager.PlayerForcefield.OnForceFieldDeactivated -= CheckCollision;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            OnCollide(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            _objectsColliding = Mathf.Max(0, _objectsColliding - 1);
        }

        public void ModifyCollider(bool isColEnabled)
        {
            _collider.enabled = isColEnabled;    
        }

        /// <summary>
        /// When forcefield dissapears checks if there is one or more objects colliding with the player
        /// </summary>
        private void CheckCollision()
        {
            if(_objectsColliding > 0)
            {
                DamagePlayer();
            }
        }

        public void OnCollide(Collider2D other)
        {
            if (other.TryGetComponent<ICollidable>(out ICollidable i))
            {
                _objectsColliding++;
                DamagePlayer();
            }
        }

        private void DamagePlayer()
        {
            //Raise the event that triggers an explosion
            _explosionEventChannel.RaiseEvent(transform.position);
            //The damage is take one live of serveral lives the player has
            _playerManager.TakeDamage(-1f);
        }
    }
}
