using Script.Bots;
using Script.Settings;
using Unity.VisualScripting;
using UnityEngine;

namespace Script.Object
{
    public class HealPrefabObject : MonoBehaviour
    {
        [SerializeField] private Collider takeColliderHeal;

        [SerializeField][Range(25,50)] private float giveHealPlayer = 25f;

       

        public void OnTriggerEnter(Collider collider)
        {
            PlayerSettings playerSettings = collider.GetComponent<PlayerSettings>();
            BotSettings botSettings = collider.GetComponent<BotSettings>();
            
            if (playerSettings != null)
            {
                playerSettings.PlayerTakeHealBuff(giveHealPlayer);
                Destroy(gameObject);
            }

            if (botSettings != null)
            {
                botSettings.BotTakeHealsBuff(giveHealPlayer);
                Destroy(gameObject);
            }
        }
    }
}