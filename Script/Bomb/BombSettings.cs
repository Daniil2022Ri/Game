using System;
using Script.Settings;
using UnityEngine;

namespace Script.Bomb
{
    public class BombSettings : MonoBehaviour
    {
        [SerializeField] private GameObject prefabBomb;
        [SerializeField] private float timeExplosionBomb = 2.5f;
        
        public GameObject GetBombPrefab() => prefabBomb;
        public float GetTimeExpl() => timeExplosionBomb;

        
    
    }
}