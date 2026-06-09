
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using Script.Settings;
using Script.Bomb;

namespace Script.Bots
{
    public class BotAgent : Agent
    {
        [Header("Components")]
        [SerializeField] private BotSettings botSettings;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform botPosition;
        [SerializeField] private BombSettings bombSettings;

        [Header("Detection")]
        [SerializeField] private LayerMask playerLayer = 1 << 8;     // Player layer
        [SerializeField] private LayerMask bombLayer = 1 << 9;       // Bomb layer
        [SerializeField] private LayerMask obstacleLayer = 1 << 10;  // Obstacle layer

        [Header("Training Settings")]
        [SerializeField] private float maxEpisodeTime = 60f;
        [SerializeField] private bool trainingMode = false; // По умолчанию inference

        // Внутренние переменные
        private Vector3 startPosition;
        private float episodeTimer;
        private bool isDead;
        private float lastBombTime;
        private bool isInExplosionZone = false;

        private void Start()
        {
            botSettings = GetComponent<BotSettings>();
            characterController = GetComponent<CharacterController>();
            bombSettings = GetComponent<BombSettings>();
            botPosition = transform;
            startPosition = transform.position;
        }
        
        private void Update()
        {
            CheckExplosionZone();
        } 

        public override void OnEpisodeBegin()
        {
            // Сброс эпизода
            transform.position = startPosition;
            isDead = false;
            episodeTimer = 0f;
            lastBombTime = 0f;

            // Сброс настроек
            if (botSettings != null)
            {
                botSettings.SetHealBot(100f);
                botSettings.SetNumberBombBot(1);
                botSettings.SetStrongExplosion(1);
                botSettings.SetMoveSpeedBot(1f);
            }
        }

        // ===== СБОР НАБЛЮДЕНИЙ =====
        public override void CollectObservations(VectorSensor sensor)
        {
            if (botSettings == null) return;

            // 1. Ближайшие препятствия (8 направлений)
            float[] angles = { 0, 45, 90, 135, 180, 225, 270, 315 };
            for (int i = 0; i < 8; i++)
            {
                float rad = angles[i] * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
                
                // Расстояние до препятствий
                RaycastHit hit;
                float dist = Physics.Raycast(transform.position, dir, out hit, 5f, obstacleLayer) 
                    ? hit.distance / 5f : 1f;
                sensor.AddObservation(dist);
            }

            // 2. Ближайшие бомбы (8 направлений)
            for (int i = 0; i < 8; i++)
            {
                float rad = angles[i] * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
                
                RaycastHit hit;
                float dist = Physics.Raycast(transform.position, dir, out hit, 5f, bombLayer) 
                    ? hit.distance / 5f : 1f;
                sensor.AddObservation(dist);
            }

            // 3. Ближайшие игроки (8 направлений)
            for (int i = 0; i < 8; i++)
            {
                float rad = angles[i] * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
                
                RaycastHit hit;
                float dist = Physics.Raycast(transform.position, dir, out hit, 10f, playerLayer) 
                    ? hit.distance / 10f : 1f;
                sensor.AddObservation(dist);
            }

            // 4. Статы бота (нормализованные)
            sensor.AddObservation(botSettings.GetHealsBot() / 100f);
            sensor.AddObservation(botSettings.GetNumberBomb() / 10f);
            sensor.AddObservation(botSettings.GetStrongExplosion() / 10f);
            sensor.AddObservation(botSettings.GetMoveSpeedBot() / 10f);

            // 5. Позиция на карте
            sensor.AddObservation(transform.position.x / 20f);
            sensor.AddObservation(transform.position.y / 15f);

            // 6. Опасность (в зоне взрыва?)
            sensor.AddObservation(IsInDanger() ? 1f : 0f);
        }

        // ===== ДЕЙСТВИЯ =====
        public override void OnActionReceived(ActionBuffers actions)
        {
            Debug.Log($"[BOT] moveAction={actions.DiscreteActions[0]}, bombAction={actions.DiscreteActions[1]}");
            if (isDead || botSettings == null) return;
            
            episodeTimer += Time.deltaTime;

            // Действие 0: Движение (0=стоп, 1=вверх, 2=вниз, 3=влево, 4=вправо)
            int moveAction = actions.DiscreteActions[0];
            
            // Действие 1: Ставить бомбу? (0=нет, 1=да)
            int bombAction = actions.DiscreteActions[1];

            // Выполняем движение
            Vector3 moveDir = Vector3.zero;
            switch (moveAction)
            {
                case 1: moveDir = Vector3.up; break;
                case 2: moveDir = Vector3.down; break;
                case 3: moveDir = Vector3.left; break;
                case 4: moveDir = Vector3.right; break;
            }
            if (moveAction == 0)
            {
                AddReward(-0.01f);
            }
            else
            {
                AddReward(0.005f); // награда за движение
            }
    
            // Награда за уклонение от опасности
            if (isInExplosionZone && moveAction != 0)
            {
                AddReward(0.05f); // убегает от взрыва
            }
            
            if (moveDir != Vector3.zero)
            {
                Move(moveDir);
            }

            // Ставим бомбу
            if (bombAction == 1 && Time.time - lastBombTime > 1f)
            {
                TryPlaceBomb();
                lastBombTime = Time.time;
            }

            // Награды
            AddReward(0.001f); // Небольшая награда за выживание
            
            if (IsInDanger())
            {
                AddReward(-0.1f); // Штраф за опасность
            }

            // Конец эпизода
            if (episodeTimer >= maxEpisodeTime || botSettings.GetHealsBot() <= 0)
            {
                EndEpisode();
            }
        }

        // ===== ХЕЛПЕРЫ =====
        private void Move(Vector3 direction)
        {
            direction.z = 0;
            direction.Normalize();
            characterController.Move(direction * botSettings.GetMoveSpeedBot() * Time.deltaTime);
        }

        private void TryPlaceBomb()
        {
            if (botSettings.GetNumberBomb() <= 0 || bombSettings == null) return;

           // Vector3 bombPos = new Vector3(
           //     Mathf.RoundToInt(botPosition.position.x),
           //     Mathf.RoundToInt(botPosition.position.y),
           //     0
           // );

           // GameObject bombPrefab = bombSettings.GetBombPrefab();
           // if (bombPrefab != null)
           // {
                //Instantiate(bombPrefab, bombPos, Quaternion.identity);
                Invoke("PlaceBomb" , 2f);
           // }
        }

        private void PlaceBomb()
        {
            GameObject bombPrefab = bombSettings.GetBombPrefab();
            Vector3 bombPos = new Vector3(
                Mathf.RoundToInt(botPosition.position.x),
                Mathf.RoundToInt(botPosition.position.y),
                0
            );
            Instantiate(bombPrefab, bombPos, Quaternion.identity);
        }

        private bool IsInDanger()
        {
            Collider[] bombs = Physics.OverlapSphere(transform.position, 3f, bombLayer);
            foreach (Collider bomb in bombs)
            {
                Vector3 pos = bomb.transform.position;
                bool sameX = Mathf.Abs(pos.x - transform.position.x) < 0.5f;
                bool sameY = Mathf.Abs(pos.y - transform.position.y) < 0.5f;

                if (sameX || sameY)
                {
                    float dist = sameX ? Mathf.Abs(pos.y - transform.position.y) : Mathf.Abs(pos.x - transform.position.x);
                    if (dist <= 2f)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        
        public void OnTookDamage(float damage)
        {
            // Штраф за получение урона (чем больше урон, тем больше штраф)
            AddReward(-damage / 25f); // -1.0 за полный удар бомбы
    
            // Дополнительный штраф за то, что не убежал
            AddReward(-0.2f);
    
            Debug.Log($"[BOT] Получил урон: {damage}, реворд: {-damage / 25f - 0.2f}");
        }
        
        private void CheckExplosionZone()
        {
            // Ищем взрывы в радиусе 1.5 юнитов (размер взрыва)
            Collider[] explosions = Physics.OverlapSphere(transform.position, 1.5f, bombLayer);
            
            // Если найдены взрывы, устанавливаем флаг
            isInExplosionZone = explosions.Length > 0;
        }

        // ===== HEURISTIC =====
        public override void Heuristic(in ActionBuffers actionsOut)
        {
            var discreteActions = actionsOut.DiscreteActions;
            
            // По умолчанию - случайные действия (для тестирования)
            discreteActions[0] = UnityEngine.Random.Range(0, 5);
            discreteActions[1] = UnityEngine.Random.Range(0, 2);
        }

        // ===== СОБЫТИЯ =====
        public void OnTookDamage()
        {
            AddReward(-0.5f);
        }

        public void OnDied()
        {
            isDead = true;
            AddReward(-1f);
            EndEpisode();
        }
    }
}
