using UnityEngine;

namespace Script.Bots
{
    public class BotVision : MonoBehaviour
    {
        [Header("Объекты для видимости бота")]
        [SerializeField] private LayerMask objectBlockDontDestroy;
        [SerializeField] private LayerMask objectBlockDestory;
        [SerializeField] private LayerMask bombPrefab;
        [SerializeField] private LayerMask playerAndBot;
        
        
    }
}