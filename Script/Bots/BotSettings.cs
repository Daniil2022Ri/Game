using System;
using UnityEngine;

namespace Script.Bots
{
    [RequireComponent(typeof(CharacterController))]
    public class BotSettings : MonoBehaviour
    {
        [SerializeField] [Range(1, 10)] private float moveSpeed = 1f;
        [SerializeField] [Range(1, 10)] private int strongExplosion = 1;
        [SerializeField] [Range(0, 10)] private int numberBomb = 1;
        [SerializeField] [Range(0, 100)] private float healsBot = 100f;

        [SerializeField] private SpriteRenderer healBotSprite;
        [SerializeField] private bool takeImortal = false;
        private float takeDamageBomb = 25f;
        
        [SerializeField] private int reloadOneBomb = 1;

        [SerializeField] private CharacterController characterController;

        [SerializeField] private bool botIsImmortal = false;

        private void Update()
        {
            if (botIsImmortal == true)
            {
                
                Invoke("DisableImmortalBot", 3f);
            }

            chekingHealAndEditHealSprite();
            if (healsBot <= 0)
            {
                gameObject.SetActive(false);
            }
        }
        
        private void chekingHealAndEditHealSprite()
        {
            if (healsBot <= 75f)
            {
                healBotSprite.transform.localScale = new Vector2(0.75f ,0.7f);
            }

            if (healsBot <= 50f)
            {
                healBotSprite.transform.localScale = new Vector2(0.50f, 0.7f);
            }

            if (healsBot <= 25f)
            {
                healBotSprite.transform.localScale = new Vector2(0.25f, 0.7f);
            }

            if (healsBot <= 0f)
            {
                healBotSprite.transform.localScale = new Vector2(0f, 0.7f);
            }
        }
        
        


        public float GetMoveSpeedBot() => moveSpeed;
        public int GetStrongExplosion() => strongExplosion;
        public int GetNumberBomb() => numberBomb;
        public float GetHealsBot() => healsBot;
        public bool GetBotIsImmortal() => botIsImmortal;

        public void BotTakeNumberBomb(int bomb)
        {
            this.numberBomb += bomb;
        }

        public void BotTakeExplosionBomb(int Explosion)
        {
            this.strongExplosion += Explosion;
        }

        public void BotTakeHealsBuff(float heal)
        {
            this.healsBot += heal;
        }

        public void BotTakeBufSpeed(float bufSpeed)
        {
            this.moveSpeed += bufSpeed;
        }
        
        
        public CharacterController GetCharacterControllerBot() => characterController;

        public void SetHealBot(float heal)
        {
            this.healsBot = heal;
        }

        public void SetMoveSpeedBot(float moveSpeed)
        {
            this.moveSpeed = moveSpeed;
        }

        public void SetStrongExplosion(int strongExplosion)
        {
            this.strongExplosion = strongExplosion;
        }

        public void SetNumberBombBot(int valueBomb)
        {
            this.numberBomb = valueBomb;
        }

        public void TakeDamageBot(float damage)
        {
            this.healsBot -= damage;
        }

        public void DisableImmortalBot()
        {
            botIsImmortal = false;
        }


        public void EnableImmortalBot()
        {
            if (!botIsImmortal)
            {
                botIsImmortal = true;
                Invoke(nameof(DisableImmortalBot), 3f);
            }
        }

        public void PlasedBombBot(int plaseBomb)
        {
            this.numberBomb -= plaseBomb;
        }
    }
}