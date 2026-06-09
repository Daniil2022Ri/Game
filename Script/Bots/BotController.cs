using System.Collections;
using System.Collections.Generic;
using Script.Bomb;
using UnityEngine;

namespace Script.Bots
{
    [RequireComponent(typeof(BotSettings))]
    public class BotController : MonoBehaviour
    {
        private BotSettings botSettings;
        private BombSettings bombSettings;
        
        [Header("Bot Sprite Animation")]
        [SerializeField] private GameObject spritePlayerMoveUp;
        [SerializeField] private GameObject spritePlayerMoveDown;
        [SerializeField] private GameObject spritePlayerMoveLeft;
        [SerializeField] private GameObject spritePlayerMoveRight;
        [SerializeField] private GameObject Immortal;

        [Header("AI Settings")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float playerDetectRange = 3f;
        [SerializeField] private float bombCooldown = 1f;
        [SerializeField] private float bombEscapeTime = 1.5f;
        [SerializeField] private LayerMask obstacleLayer;
        [SerializeField] private LayerMask destructibleLayer;
        [SerializeField] private LayerMask playerLayer;
        
        private Vector3 targetPosition;
        private Vector3 currentDirection;
        private bool isMoving = false;
        private bool isEscaping = false;
        
        private float lastBombTime;
        private Transform playerTransform;

        private readonly Vector3[] directions = new Vector3[]
        {
            Vector3.up, Vector3.down, Vector3.left, Vector3.right
        };

        private void Start()
        {
            botSettings = GetComponent<BotSettings>();
            bombSettings = GetComponent<BombSettings>();
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                playerTransform = player.transform;

            SnapToGrid();
            targetPosition = transform.position;
            PickRandomDirection();
        }

        private void Update()
        {
            if (botSettings.GetHealsBot() <= 0) return;
            if (botSettings.GetBotIsImmortal() == true)
            {
                Immortal.SetActive(true);
            }
            else
            {
                Immortal.SetActive(false);
            }

            if (isMoving)
            {
                MoveToTarget();
                return;
            }

            MakeDecision();
        }

        // ─── GRID MOVEMENT ────────────────────────

        private void SnapToGrid()
        {
            transform.position = new Vector3(
                Mathf.RoundToInt(transform.position.x),
                Mathf.RoundToInt(transform.position.y),
                0
            );
        }

        private void MoveToTarget()
        {
            Vector3 moveDir = (targetPosition - transform.position).normalized;
            float step = moveSpeed * Time.deltaTime;
            float distance = Vector3.Distance(transform.position, targetPosition);

            // ⭐ ПРОВЕРКА: не появилось ли препятствие по пути?
            if (IsObstacleAtPosition(targetPosition))
            {
                // Стена появилась — останавливаемся и пересчитываем
                isMoving = false;
                SnapToGrid();
                return;
            }

            if (step >= distance)
            {
                transform.position = targetPosition;
                isMoving = false;
                SnapToGrid();
            }
            else
            {
                transform.position += moveDir * step;
                UpdateAnimation();
            }
        }

        private void SetTarget(Vector3 direction)
        {
            currentDirection = direction;
            targetPosition = transform.position + direction;
            
            // ⭐ Проверяем ещё раз перед движением — вдруг там уже стена
            if (IsObstacleAtPosition(targetPosition))
            {
                // Не двигаемся, меняем направление
                PickRandomFreeDirection();
                if (!IsObstacleAtPosition(transform.position + currentDirection))
                {
                    targetPosition = transform.position + currentDirection;
                    isMoving = true;
                }
            }
            else
            {
                isMoving = true;
            }
        }

        // ─── ПРИНЯТИЕ РЕШЕНИЯ ─────────────────────

        private void MakeDecision()
        {
            // 1. Проверяем игрока рядом (по расстоянию ИЛИ по коллайдеру)
            if (CheckPlayerNearby())
            {
                TryDropBomb();
                EscapeFromBomb();
                return;
            }

            // 2. Проверяем разрушаемый блок впереди
            if (IsDestructibleInDirection(currentDirection))
            {
                TryDropBomb();
                EscapeFromBomb();
                return;
            }

            // 3. Проверяем препятствие впереди
            if (IsObstacleInDirection(currentDirection))
            {
                PickRandomFreeDirection();
            }

            // 4. Иногда меняем направление случайно (20% шанс)
            if (Random.value < 0.2f)
            {
                PickRandomFreeDirection();
            }

            // 5. Двигаемся в текущем направлении
            if (!IsObstacleInDirection(currentDirection))
            {
                SetTarget(currentDirection);
            }
            else
            {
                PickRandomFreeDirection();
                if (!IsObstacleInDirection(currentDirection))
                {
                    SetTarget(currentDirection);
                }
            }
        }

        // ─── 3D ПРОВЕРКИ ──────────────────────────

        // ⭐ Проверка конкретной позиции (универсальная)
        private bool IsObstacleAtPosition(Vector3 pos)
        {
            Collider[] obstacles = Physics.OverlapSphere(pos, 0.45f, obstacleLayer);
            return obstacles.Length > 0;
        }

        private bool IsObstacleInDirection(Vector3 dir)
        {
            Vector3 checkPos = transform.position + dir;
            return IsObstacleAtPosition(checkPos);
        }

        private bool IsDestructibleInDirection(Vector3 dir)
        {
            Vector3 checkPos = transform.position + dir;
            Collider[] hits = Physics.OverlapSphere(checkPos, 0.45f, destructibleLayer);
            return hits.Length > 0;
        }

        // ⭐ Проверка игрока: по расстоянию ИЛИ по коллайдеру в соседней клетке
        private bool CheckPlayerNearby()
        {
            if (playerTransform == null) return false;

            // По расстоянию
            float dist = Vector3.Distance(transform.position, playerTransform.position);
            if (dist <= playerDetectRange) return true;

            // ⭐ По коллайдеру в соседних клетках (4 направления)
            foreach (Vector3 dir in directions)
            {
                Vector3 checkPos = transform.position + dir;
                Collider[] players = Physics.OverlapSphere(checkPos, 0.45f, playerLayer);
                if (players.Length > 0) return true;
            }

            // Игрок в той же клетке?
            Collider[] sameCell = Physics.OverlapSphere(transform.position, 0.45f, playerLayer);
            if (sameCell.Length > 0) return true;

            return false;
        }

        // ─── БОМБЫ ────────────────────────────────

        private void TryDropBomb()
        {
            if (Time.time - lastBombTime < bombCooldown) return;
            if (botSettings.GetNumberBomb() <= 0) return;

            Vector3 bombPos = new Vector3(
                Mathf.RoundToInt(transform.position.x),
                Mathf.RoundToInt(transform.position.y),
                0
            );

            GameObject bombObj = Instantiate(bombSettings.GetBombPrefab(), bombPos, Quaternion.identity);
    
            BombEntity bombScript = bombObj.GetComponent<BombEntity>();
            if (bombScript != null)
            {
                bombScript.SetExplosionPower(botSettings.GetStrongExplosion());
            }

            botSettings.PlasedBombBot(1);
            lastBombTime = Time.time;
            StartCoroutine(ReloadBombAfterDelay(3f));
        }

        private IEnumerator ReloadBombAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            botSettings.SetNumberBombBot(botSettings.GetNumberBomb() + 1);
        }

        // ─── УБЕГАНИЕ ─────────────────────────────

        private void EscapeFromBomb()
        {
            isEscaping = true;
            Vector3 escapeDir = -currentDirection;
            
            if (!IsObstacleInDirection(escapeDir))
            {
                SetTarget(escapeDir);
            }
            else
            {
                PickRandomFreeDirection();
                if (!IsObstacleInDirection(currentDirection))
                {
                    SetTarget(currentDirection);
                }
            }

            StartCoroutine(StopEscaping());
        }

        private IEnumerator StopEscaping()
        {
            yield return new WaitForSeconds(bombEscapeTime);
            isEscaping = false;
        }

        // ─── ВЫБОР НАПРАВЛЕНИЯ ────────────────────

        private void PickRandomDirection()
        {
            currentDirection = directions[Random.Range(0, directions.Length)];
        }

        private void PickRandomFreeDirection()
        {
            List<Vector3> freeDirs = new List<Vector3>();

            foreach (Vector3 dir in directions)
            {
                if (!IsObstacleInDirection(dir))
                {
                    freeDirs.Add(dir);
                }
            }

            if (freeDirs.Count > 0)
            {
                currentDirection = freeDirs[Random.Range(0, freeDirs.Count)];
            }
        }

        // ─── АНИМАЦИЯ ─────────────────────────────

        private void UpdateAnimation()
        {
            spritePlayerMoveUp.SetActive(false);
            spritePlayerMoveDown.SetActive(false);
            spritePlayerMoveLeft.SetActive(false);
            spritePlayerMoveRight.SetActive(false);

            if (currentDirection == Vector3.up)
                spritePlayerMoveUp.SetActive(true);
            else if (currentDirection == Vector3.down)
                spritePlayerMoveDown.SetActive(true);
            else if (currentDirection == Vector3.left)
                spritePlayerMoveLeft.SetActive(true);
            else if (currentDirection == Vector3.right)
                spritePlayerMoveRight.SetActive(true);
        }

        // ─── ВИЗУАЛИЗАЦИЯ ─────────────────────────

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(targetPosition, Vector3.one * 0.9f);
            
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, currentDirection);
            
            // ⭐ Показываем радиус проверки игрока
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, playerDetectRange);
            
            foreach (Vector3 dir in directions)
            {
                Gizmos.DrawWireSphere(transform.position + dir, 0.45f);
            }
            
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + currentDirection, 0.45f);
        }
    }
}