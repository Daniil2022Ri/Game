using UnityEngine;

namespace Script.Settings
{
    public class PlayerSettings : MonoBehaviour
    {
        [SerializeField] private GameObject buttonRestart;


        [SerializeField] private GameObject shealdPlayerImmortal;
        [SerializeField] [Range(1, 10)] private float moveSpeed = 1f;
        [SerializeField] [Range(1, 10)] private int strongExplosion = 1;
        [SerializeField] [Range(0, 10)] private int numberBomb = 1;
        [SerializeField] [Range(0, 100)] private float healsPlayer = 100f;

        [SerializeField] private SpriteRenderer healPlayerSprite;
        [SerializeField] private bool takeImortal = false;
        private float takeDamageBomb = 25f;
        
        [SerializeField] private int reloadOneBomb = 1;

        [SerializeField] private CharacterController characterController;

        private void Start()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (healsPlayer <= 0)
            {
                gameObject.SetActive(false);
                buttonRestart.SetActive(true);
            }
            else
            {
                buttonRestart.SetActive(false);
            }

            chekingHealAndEditHealSprite();
            if (takeImortal == true)
            { 
                shealdPlayerImmortal.SetActive(true);
                Invoke("DropImmortal" , 3f);
            }

        }

        public CharacterController GetCharacterController() => characterController;

        private void chekingHealAndEditHealSprite()
        {
            if (healsPlayer <= 75f)
            {
                healPlayerSprite.transform.localScale = new Vector2(0.75f ,0.7f);
            }

            if (healsPlayer <= 50f)
            {
                healPlayerSprite.transform.localScale = new Vector2(0.50f, 0.7f);
            }

            if (healsPlayer <= 25f)
            {
                healPlayerSprite.transform.localScale = new Vector2(0.25f, 0.7f);
            }

            if (healsPlayer <= 0f)
            {
                healPlayerSprite.transform.localScale = new Vector2(0f, 0.7f);
            }
        }
        
        
        
        

        public float GetMoveSpeed() => moveSpeed;
        public int GetStrongExplosion() => strongExplosion;
        public int GetNumberBomb() => numberBomb;
        public float GetHealsPlayer() => healsPlayer;


        public void GetReloadBomb(int bombReload) => this.reloadOneBomb = bombReload;


        public void SetMoveSpeed(float moveSpeed) => this.moveSpeed = moveSpeed;
        public void SetStrongExplosion(int strongExplosion) => this.strongExplosion = strongExplosion;
        public void SetNumberBomb(int numberBomb) => this.numberBomb = numberBomb;
        public void SetHealsPlayer(float healsPlayer) => this.healsPlayer = healsPlayer;

        public void MinusNumberBombOne(int useNowBomb)
        {
            this.numberBomb = --useNowBomb;
        }

        public void ReloadOneBomb(int inventoryBomb)
        {
             numberBomb += inventoryBomb;
        }

        public void PlayerTakeHealBuff(float heal)
        {
            this.healsPlayer += heal;
        }

        public void PlayerTakeBuffSpeed(float buffSpeed)
        {
            this.moveSpeed += buffSpeed;
        }

        public void PlayerTakeBuffExplosion(int buffStrongExp)
        {
            this.healsPlayer += buffStrongExp;
        }

        public void PlayerTakeBuffBombNumber(int buffBomb)
        {
            this.numberBomb += buffBomb;
        }

        public void PlayerTakeDamage(float damageBomb)
        {
            this.healsPlayer -= damageBomb;
            
        }

        public bool GetImmortalPlayer() => takeImortal;

        public void SetImmortalPlayer(bool immortal)
        {
            if (immortal == false)
            {
                takeImortal = true; 
            }
        }

        public void DropImmortal()
        {
            takeImortal = false;
            shealdPlayerImmortal.SetActive(false);
        }

    }
}