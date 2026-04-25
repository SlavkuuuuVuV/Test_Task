using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private SceneMaker sceneMaker;
    private Vector2 startPos;

private void Update() 
{
    if (Input.GetMouseButtonDown(0))
    {
        startPos = Input.mousePosition;
    }
    if (Input.GetMouseButtonUp(0))
    {
        Swipe();
    }
}

private void Swipe() 
{
    Vector2 endPos = Input.mousePosition;
    Vector2 delta = endPos - startPos;
    
    if (delta.magnitude > 50) 
    {
        Vector2Int direction = Vector2Int.zero;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y)) 
            direction = delta.x > 0 ? Vector2Int.right : Vector2Int.left;
        else 
            direction = delta.y > 0 ? Vector2Int.up : Vector2Int.down;

        sceneMaker.OnSwipe(direction);
    }
}

}
