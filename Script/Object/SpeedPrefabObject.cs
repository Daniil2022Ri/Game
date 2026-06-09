using Script.Bots;
using Script.Settings;
using Unity.VisualScripting;
using UnityEngine;

namespace Script.Object
{
    public class SpeedPrefabObject : MonoBehaviour
    {
        [SerializeField] private Collider takeColliderHeal;

        [SerializeField] private float giveMoveSpeedBuf = 1f;

        

        public void OnTriggerEnter(Collider collider)
        {
            PlayerSettings playerSettings = collider.GetComponent<PlayerSettings>();
            BotSettings botSettings = collider.GetComponent<BotSettings>();
            
            if (playerSettings != null)
            {
                playerSettings.PlayerTakeBuffSpeed(giveMoveSpeedBuf);
                Destroy(gameObject);
            }

            if (botSettings != null)
            {
                botSettings.BotTakeBufSpeed(giveMoveSpeedBuf);
                Destroy(gameObject);
            }
        }
    }
}