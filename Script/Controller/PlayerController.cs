using System;
using System.Collections;
using System.Collections.Generic;
using Script.Bomb;
using Script.Settings;
using UnityEngine;

namespace Script.Controller
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Sprite Animation")]
        [SerializeField]private GameObject spritePlayerMoveUp;
        [SerializeField]private GameObject spritePlayerMoveDown;
        [SerializeField]private GameObject spritePlayerMoveLeft;
        [SerializeField]private GameObject spritePlayerMoveRight;
        
        [SerializeField]private PlayerSettings playerSettings;
        [SerializeField] private BombSettings bombSettings;

        [SerializeField]private Transform playerPosition;

        private void Start()
        {
            playerSettings = GetComponent<PlayerSettings>();
            bombSettings = GetComponent<BombSettings>();
        }

        private void Update()
        {
            playerControllerMoving(playerSettings.GetCharacterController(), playerSettings.GetMoveSpeed());
            animationPlayerMoving();
            playerDropingBomb(bombSettings.GetBombPrefab(), playerPosition);
        }

        private void playerControllerMoving(CharacterController playerController, float moveSpeed)
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector3 moveDirection = new Vector3( horizontal, vertical, 0 );
            
            playerController.Move(moveDirection * moveSpeed * Time.deltaTime);
        }

        private void animationPlayerMoving()
        {
            if (Input.GetKey(KeyCode.W))
            {
                spritePlayerMoveUp.SetActive(true);
                spritePlayerMoveDown.SetActive(false);
                spritePlayerMoveLeft.SetActive(false);
                spritePlayerMoveRight.SetActive(false);
            }
            if (Input.GetKey(KeyCode.S))
            {
                spritePlayerMoveUp.SetActive(false);
                spritePlayerMoveDown.SetActive(true);
                spritePlayerMoveLeft.SetActive(false);
                spritePlayerMoveRight.SetActive(false);
            }

            if (Input.GetKey(KeyCode.A))
            {
                spritePlayerMoveUp.SetActive(false);
                spritePlayerMoveDown.SetActive(false);
                spritePlayerMoveLeft.SetActive(true);
                spritePlayerMoveRight.SetActive(false);
            }

            if (Input.GetKey(KeyCode.D))
            {
                spritePlayerMoveUp.SetActive(false);
                spritePlayerMoveDown.SetActive(false);
                spritePlayerMoveLeft.SetActive(false);
                spritePlayerMoveRight.SetActive(true);
            }
        }

        private void playerDropingBomb(GameObject prefabBomb, Transform positionDropingBomb)
        {
            if (playerSettings.GetNumberBomb() != 0 && Input.GetKeyUp(KeyCode.Space))
            {
                // Округляем позицию до центра клетки
                Vector3 bombPos = new Vector3(
                    Mathf.RoundToInt(positionDropingBomb.position.x),
                    Mathf.RoundToInt(positionDropingBomb.position.y),
                    0
                );

                // Спавним бомбу
                GameObject bombObj = Instantiate(prefabBomb, bombPos, prefabBomb.transform.rotation);
        
                // ⭐ Передаём силу взрыва из PlayerSettings
                BombEntity bombEntityScript = bombObj.GetComponent<BombEntity>();
                if (bombEntityScript != null)
                {
                    bombEntityScript.SetExplosionPower(playerSettings.GetStrongExplosion());
                }

                playerSettings.MinusNumberBombOne(playerSettings.GetNumberBomb());
                StartCoroutine(ReloadBombCoroutine());
            }
        }
        private IEnumerator ReloadBombCoroutine()
        {
            yield return new WaitForSeconds(3f);
            playerSettings.ReloadOneBomb(1);
        }

        private void reloadBomb()
        {
            playerSettings.ReloadOneBomb(1);
        }
    }
}