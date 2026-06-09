using Script.Bots;
using Script.DestoryBlock;
using Script.Settings;
using UnityEngine;

namespace Script.Bomb
{
    public class Explosion : MonoBehaviour
    {
        [SerializeField] private LayerMask damageLayer;  // Слой игроков и ботов
        [SerializeField] private LayerMask destructibleLayer;  // Слой разрушаемых блоков
        
        private bool hasDealtDamage = false;

        private void Start()
        {
            DealDamage();
            Destroy(gameObject, 0.5f);
        }

        private void DealDamage()
        {
            if (hasDealtDamage) return;
            hasDealtDamage = true;

            // ⭐ 3D OverlapSphere — проверяем кто рядом
            Collider[] hits = Physics.OverlapSphere(transform.position, 0.4f, damageLayer);

            foreach (Collider hit in hits)
            {
                // Урон игроку
                PlayerSettings player = hit.GetComponent<PlayerSettings>();
                if (player != null && !player.GetImmortalPlayer())
                {
                    player.PlayerTakeDamage(25f);
                    player.SetImmortalPlayer(true);
                }

                // Урон боту
                BotSettings bot = hit.GetComponent<BotSettings>();
                if (bot != null && !bot.GetBotIsImmortal())
                {
                    bot.TakeDamageBot(25f);
                    bot.EnableImmortalBot();
                }
            }

            // ⭐ Разрушаем блоки (3D)
            Collider[] blockHits = Physics.OverlapSphere(transform.position, 0.4f, destructibleLayer);
            foreach (Collider block in blockHits)
            {
                BlockDestroy blockDestroy = block.GetComponent<BlockDestroy>();
                if (blockDestroy != null)
                {
                    blockDestroy.TakeDamage(25);
                }
            }
        }

        // На случай если кто-то зашёл в взрыв после спавна
        private void OnTriggerStay(Collider other)
        {
            

            PlayerSettings player = other.GetComponent<PlayerSettings>();
            if (player != null && player.GetImmortalPlayer() == false)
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

            // Разрушаем блок при входе
            BlockDestroy block = other.GetComponent<BlockDestroy>();
            if (block != null)
            {
                block.TakeDamage(25f);
            }
        }
    }
}