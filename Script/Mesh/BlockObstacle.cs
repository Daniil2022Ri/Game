using UnityEngine;
using UnityEngine.AI;

namespace Script.Mesh
{
    public class BlockObstacle : MonoBehaviour
    {
        private NavMeshObstacle obstacle;

        private void Start()
        {
            obstacle = GetComponent<NavMeshObstacle>();
            if (obstacle == null)
            {
                obstacle = gameObject.AddComponent<NavMeshObstacle>();
            }
        
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.size = new Vector3(0.9f, 0.9f, 1f); // Чуть меньше клетки
            obstacle.carving = true; // Вырезает в NavMesh динамически
        }
 
    }
}