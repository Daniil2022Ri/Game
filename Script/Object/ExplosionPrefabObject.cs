using Script.Bots;
using Script.Settings;
using UnityEngine;

namespace Script.Object
{
    public class ExplosionPrefabObject : MonoBehaviour
    {
        [SerializeField] private Collider takeColliderHeal;

        [SerializeField] private int giveBuffStrongExp = 1;

        

        public void OnTriggerEnter(Collider collider)
        {
            PlayerSettings playerSettings = collider.GetComponent<PlayerSettings>();
            BotSettings botSettings = collider.GetComponent<BotSettings>();
            if (playerSettings != null)
            {
                playerSettings.PlayerTakeBuffExplosion(giveBuffStrongExp);
                Destroy(gameObject);
            }

            if (botSettings != null)
            {
                botSettings.BotTakeExplosionBomb(giveBuffStrongExp);
                Destroy(gameObject);
            }
            
        }
    }
}