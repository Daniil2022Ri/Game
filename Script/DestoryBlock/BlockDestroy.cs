using UnityEngine;

namespace Script.DestoryBlock
{
    public class BlockDestroy : MonoBehaviour
    {
        [SerializeField][Range(0,25)] private float health = 25f;
        [SerializeField] private GameObject[] dropPrefabs;
        [SerializeField] private float dropChance = 0.3f;

        public void TakeDamage(float damage)
        {
            health -= damage;
            
            if (health <= 0)
            {
                DestroyBlock();
            }
        }

        private void DestroyBlock()
        {
            if (dropPrefabs != null && dropPrefabs.Length > 0 && Random.value < dropChance)
            {
                int randomIndex = Random.Range(0, dropPrefabs.Length);
                Instantiate(dropPrefabs[randomIndex], transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}