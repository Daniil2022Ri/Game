using Script.Bots;
using Script.Settings;
using UnityEngine;

namespace Script.Object
{
    public class BombNumberPrefabObject : MonoBehaviour
    {
        [SerializeField] private Collider takeColliderHeal;

        [SerializeField]private int giveBombBuff = 1;

        

        public void OnTriggerEnter(Collider collider)
        {
            PlayerSettings playerSettings = collider.GetComponent<PlayerSettings>();
            BotSettings botSettings = collider.GetComponent<BotSettings>();
            if (playerSettings != null)
            {
                playerSettings.PlayerTakeBuffBombNumber(giveBombBuff);
                
                Destroy(gameObject);
            }

            if (botSettings != null)
            {
                botSettings.BotTakeNumberBomb(giveBombBuff);
                Destroy(gameObject);
            }
        }
    }
}