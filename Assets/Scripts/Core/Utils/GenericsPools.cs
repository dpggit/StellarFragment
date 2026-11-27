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
using UnityEngine.Pool;
using System;
using System.Collections.Generic;

namespace StellarFragment
{
    public class GenericsPools<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private ObjectPool<T> _pool;

        // Callbacks to inject specific logic
        private readonly Action<T> _onGetCallback;
        private readonly Action<T> _onReleaseCallback;

        private readonly List<T> _activeItems = new List<T>();
        public IReadOnlyList<T> ActiveItems => _activeItems;

       // private readonly List<T> _allItems = new List<T>();
       // public IReadOnlyList<T> AllItems => _allItems;

        public GenericsPools(T prefab, int poolInicial = 10, int poolMaximo = 50, Transform parent = null,
                                Action<T> onGet = null, Action<T> onRelease = null)
        {
            _prefab = prefab;
            _parent = parent;
            _onGetCallback = onGet;
            _onReleaseCallback = onRelease;

            _pool = new ObjectPool<T>(
                CreateInstance,
                OnGetFromPool,
                OnReleaseToPool,
                OnDestroyPoolObject,
                true,
                poolInicial,
                poolMaximo
            );
        }

        /// <summary>
        /// Called when use the .get method after instancing the pool
        /// </summary>
        /// <returns></returns>
        private T CreateInstance()
        {
            T instance = UnityEngine.Object.Instantiate(_prefab, _parent);
            //_allItems.Add(instance);
            return instance;
        }

        private void OnGetFromPool(T instance)
        {
            instance.gameObject.SetActive(true);
            _activeItems.Add(instance);
            _onGetCallback?.Invoke(instance);
        }

        private void OnReleaseToPool(T instance)
        {
            _onReleaseCallback?.Invoke(instance);
            instance.gameObject.SetActive(false);
            _activeItems.Remove(instance);
        }

        private void OnDestroyPoolObject(T instance)
        {
            // Also unsubscribe here for safety reasons if the item is destroyed for exceeding the MaxSize limit
            _onReleaseCallback?.Invoke(instance);
            _activeItems.Remove(instance);
            //_allItems.Remove(instance);
            UnityEngine.Object.Destroy(instance.gameObject);
        }

        public T Get() => _pool.Get();
        public void Release(T instance) => _pool.Release(instance);
    }
}
