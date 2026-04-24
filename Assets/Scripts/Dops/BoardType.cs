using UnityEngine;

public enum EntityType
{
        RedCube,       // Кубы с прыжками
        BlueCube,      // Непрыгающие кубы
        Spike          // Шипы
}

public class BoardType : MonoBehaviour
{
    public EntityType type; 
    public Vector2Int pos;  
}