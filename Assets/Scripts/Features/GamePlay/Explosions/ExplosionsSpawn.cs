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
using System.Collections;

namespace StellarFragment
{
    public class ExplosionsSpawn : MonoBehaviour
    {
        public void SpawnExplosion(Vector3 position, GenericsPools<Explosion> explosionsPool)
        {
            Explosion explosion = explosionsPool.Get();
            if (explosion != null)
            {
                explosion.transform.position = position;
                explosion.ParticleSystem.Play();
                explosion.AudioSource.Play();
                StartCoroutine(WaitToDie(explosion));
            }
        }

        /// <summary>
        /// Disables the explosion after the time set, which should be when the particles have dissapeared
        /// </summary>
        /// <param name="explosion"></param>
        /// <returns></returns>
        private IEnumerator WaitToDie(Explosion explosion)
        {
            yield return new WaitForSeconds(ExplosionDataSO.Instance.TimeToBeDisabled);
            explosion.Die();
        }
    }
}
