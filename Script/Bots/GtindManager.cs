using UnityEngine;

namespace Script.Bots
{
    public class GtindManager : MonoBehaviour
    {
        [Header("Settings Size Map")]
        [SerializeField][Range(0,30)] private int width = 17;
        [SerializeField][Range(0, 30)] private int height = 11;

        [SerializeField] private float cellSize = 1f;

        [Header("Settings Layers")] 
        [SerializeField] private LayerMask wallLayer;
        [SerializeField] private LayerMask destroyBlock;
        [SerializeField] private LayerMask bomb;
        [SerializeField] private LayerMask botAndPlayer;

        private CellType[,] grid;
        public enum CellType {Empty, Wall, BlockDestory, Bomb, Danger, Player}
    }
}