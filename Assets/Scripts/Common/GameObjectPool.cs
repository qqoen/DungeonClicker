using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    public class GameObjectPool
    {
        private readonly Stack<GameObject> _pool = new();

        public GameObject GetInstance(GameObject prefab)
        {
            if (_pool.TryPop(out GameObject instance))
            {
                instance.SetActive(true);
                return instance;
            }
            else
            {
                return Object.Instantiate(prefab);
            }
        }

        public void Recycle(GameObject instance)
        {
            _pool.Push(instance);
            instance.SetActive(false);
        }
    }
}