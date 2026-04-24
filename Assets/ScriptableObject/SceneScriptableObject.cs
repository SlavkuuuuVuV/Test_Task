using UnityEngine;

[CreateAssetMenu(fileName = "BoardSO", menuName = "Board/Create/SceneScriptableObject")]
public class SceneScriptableObject : ScriptableObject
{
    public GameObject GridPrefab;
    public int sizeByX;
    public int sizeByY;
    public GameObject RedCube;
    public GameObject BlueCube;
    public GameObject Triangle;

}
