using System.Collections;
using Script.DestoryBlock;
using UnityEngine;

namespace Script.Bomb
{
    public class BombEntity : MonoBehaviour
    {
        [SerializeField] private float timeDestroy = 3f;
        [SerializeField] private GameObject prefabExplosion;
        [SerializeField] private AudioClip audioExplosion;

        private RaycastHit hit3d;
        private RaycastHit2D hit2D;
        
        private int explosionPower = 1;

        public void SetExplosionPower(int power)
        {
            explosionPower = Mathf.Clamp(power, 1, 10);
            Debug.Log($"💣 Бомба! Сила: {explosionPower}");
        }

        private void Start()
        {
            StartCoroutine(ExplodeTimer());
        }

        private IEnumerator ExplodeTimer()
        {
            yield return new WaitForSeconds(timeDestroy);
            Explode();
            Destroy(gameObject);
        }

        private void Explode()
        {
            if (audioExplosion != null)
                AudioSource.PlayClipAtPoint(audioExplosion, transform.position);

            // Центр
            SpawnExplosion(transform.position);

            CastExplosion(Vector2.up);
            CastExplosion(Vector2.down);
            CastExplosion(Vector2.left);
            CastExplosion(Vector2.right);
        }
        private void CastExplosion(Vector2 direction)
        {
            // Raycast на explosionPower клеток
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, explosionPower, 
                LayerMask.GetMask("NotDestroyBlock", "DestroyBlock"));

            // Расстояние до препятствия или explosionPower если нет препятствия
            int distance = hit.collider != null 
                ? Mathf.FloorToInt(hit.distance) 
                : explosionPower;

            // Спавним взрыв на каждую клетку до препятствия (включительно если разрушаемый)
            for (int i = 1; i <= distance; i++)
            {
                Vector3 pos = transform.position + (Vector3)(direction * i);
        
                // Если попали в блок — спавним на нём и стоп
                if (i == distance && hit.collider != null && hit.collider.CompareTag("DestroyBlock"))
                {
                    SpawnExplosion(pos);
                    hit.collider.GetComponent<BlockDestroy>()?.TakeDamage(100);
                    break;
                }
        
                // Если стена — не спавним на ней, стоп
                if (i == distance && hit.collider != null && hit.collider.CompareTag("NotDestroyBlock"))
                    break;
            
                SpawnExplosion(pos);
            }
        }
        private void SpawnExplosion(Vector3 position)
        {
            Instantiate(prefabExplosion, position, Quaternion.identity);
        }

        // ⭐ Возвращает false если встретил стену или блок (блокирует дальнейший взрыв)
        /*
        private bool SpawnExplosion(Vector3 position)
        {
            // Проверяем 5 точек в клетке (центр + углы)
            Vector2[] checkPoints = new Vector2[]
            {
                position,                                    // центр
                position + new Vector3(0.3f, 0.3f),         // правый верх
                position + new Vector3(-0.3f, 0.3f),        // левый верх
                position + new Vector3(0.3f, -0.3f),        // правый низ
                position + new Vector3(-0.3f, -0.3f)        // левый низ
            };

            // Проверяем стену
            foreach (var point in checkPoints)
            {
                Collider2D wall = Physics2D.OverlapPoint(point, LayerMask.GetMask("Obstacle"));
                if (wall != null)
                {
                    Debug.Log($"🧱 Стена {wall.name} на {point}");
                    return false;
                }
            }

            // Спавним взрыв
            Instantiate(prefabExplosion, position, Quaternion.identity);
            Debug.Log($"🔥 Взрыв на {position}");

            // Проверяем блок
            foreach (var point in checkPoints)
            {
                Collider2D block = Physics2D.OverlapPoint(point, LayerMask.GetMask("Destructible"));
                if (block != null)
                {
                    Debug.Log($"📦 Блок {block.name} на {point}");
                    block.GetComponent<BlockDestroy>()?.TakeDamage(100);
                    return false;
                }
            }

            return true;
        }
        */
    }
}