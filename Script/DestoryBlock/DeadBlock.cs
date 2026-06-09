using Script.Bots;
using Script.Settings;
using UnityEngine;

namespace Script.DestoryBlock
{
    public class DeadBlock : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            
            PlayerSettings player = other.GetComponent<PlayerSettings>();
            if (player != null && !player.GetImmortalPlayer())
            {
                player.PlayerTakeDamage(25f);
                player.SetImmortalPlayer(true);
            }

            BotSettings bot = other.GetComponent<BotSettings>();
            if (bot != null && !bot.GetBotIsImmortal())
            {
                bot.TakeDamageBot(25f);
                bot.EnableImmortalBot();
            }


        }
    }
}