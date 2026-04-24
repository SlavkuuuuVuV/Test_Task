using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;


public class SceneMaker : MonoBehaviour
{
    public enum CellType { Empty, Cube, BlueCube, Spike }

    [Header("Settings")]
    private GameObject gridPrefab;
    [SerializeField] private SceneScriptableObject boardParametrs;
    private int sizeByX;
    private int sizeByY;
    private GameObject redCubes;
    private GameObject blueCubes;
    private GameObject triangles;
    [SerializeField] private AudioSource whooshSound;
    [SerializeField] private AudioSource jumpSound;

    private List<Vector2Int> freeCells = new List<Vector2Int>();
    private CellType[,] logicGrid;
    private Transform[,] visualGrid;

   

    private void Start()
    {
        gridPrefab = boardParametrs.GridPrefab;
        sizeByX = boardParametrs.sizeByX;
        sizeByY = boardParametrs.sizeByY;
        redCubes = boardParametrs.RedCube;
        blueCubes = boardParametrs.BlueCube;
        triangles = boardParametrs.Triangle;
        logicGrid = new CellType[sizeByX, sizeByY];
        visualGrid = new Transform[sizeByX, sizeByY];

        BuildBoard(); 
        FitCamera(sizeByX,sizeByY);
        SetupObjects();
    }

    private void BuildBoard()
    {
        for (int x = 0; x < sizeByX; x++)
        {
            for (int y = 0; y < sizeByY; y++)
            {
                GameObject cell = Instantiate(gridPrefab, new Vector2(x, y), Quaternion.identity);

                cell.name = $"Cell_{x}_{y}";

                cell.transform.parent = transform;

                freeCells.Add(new Vector2Int(x, y));
            }
        }
       
    }

    private void FitCamera(int width, int height)
    {

        Camera cam = Camera.main;

        float centerX = (width - 1) / 2f;
        float centerY = (height - 1) / 2f;
        cam.transform.position = new Vector3(centerX, centerY, -9.7f);


        float padding = 1.1f;
        float screenAspect = (float)Screen.width / (float)Screen.height;
        float gridAspect = (float)width / (float)height;

        if (screenAspect >= gridAspect)
        {
            cam.orthographicSize = (height / 2f) * padding;
        }
        else
        {
            cam.orthographicSize = (width / screenAspect / 2f) * padding;
        }

    }

    private void SetupObjects()
    {
        //BlueCubes
        for (int i = 0; i < (Mathf.RoundToInt(sizeByX + sizeByY) / Random.Range(1, 7)); i++)
        {
            if (freeCells.Count == 0) break;

            int randomIndex = Random.Range(0, freeCells.Count);
            Vector2Int pos = freeCells[randomIndex];


            logicGrid[pos.x, pos.y] = CellType.BlueCube;
            GameObject bc = Instantiate(blueCubes, new Vector3(pos.x, pos.y, 0f), Quaternion.identity);
            visualGrid[pos.x, pos.y] = bc.transform;
            freeCells.RemoveAt(randomIndex);
        }

        //RedCubes
        for (int i = 0; i < Random.Range(1,4);i++)
        {
            if (freeCells.Count == 0) break;

            int randomIndex = Random.Range(0, freeCells.Count);
            Vector2Int pos = freeCells[randomIndex];


            logicGrid[pos.x, pos.y] = CellType.Cube;
            GameObject rc = Instantiate(redCubes, new Vector3(pos.x, pos.y, 0f), Quaternion.identity);
            visualGrid[pos.x, pos.y] = rc.transform;
            freeCells.RemoveAt(randomIndex);
        }

        //Triangles
        for (int i = 0; i < (Mathf.RoundToInt(sizeByX + sizeByY) / 2); i++)
        {
            if (freeCells.Count == 0) break;

            int randomIndex = Random.Range(0, freeCells.Count);
            Vector2Int pos = freeCells[randomIndex];


            logicGrid[pos.x, pos.y] = CellType.Spike;
            GameObject sp = Instantiate(triangles, new Vector3(pos.x, pos.y - 0.16f, 0f), Quaternion.identity);
            visualGrid[pos.x, pos.y] = sp.transform;
            freeCells.RemoveAt(randomIndex);
        }
        


    }

    public void OnSwipe(Vector2Int direction)
    {
        List<Vector2Int> cubes = new List<Vector2Int>();
        for (int x = 0; x < sizeByX; x++)
        {
            for (int y = 0; y < sizeByY; y++)
            {
                if (logicGrid[x, y] == CellType.Cube || logicGrid[x, y] == CellType.BlueCube)
                {
                    cubes.Add(new Vector2Int(x, y));
                    Debug.LogFormat($"{x}_{y}");
                }
            }
        }

        if (direction.x > 0) cubes.Sort((a, b) => b.x.CompareTo(a.x));
        else if (direction.x < 0) cubes.Sort((a, b) => a.x.CompareTo(b.x));
        else if (direction.y > 0) cubes.Sort((a, b) => b.y.CompareTo(a.y));
        else if (direction.y < 0) cubes.Sort((a, b) => a.y.CompareTo(b.y));

        foreach (var cubePos in cubes)
        {
            MoveCube(cubePos, direction);
        }
    }

    private void MoveCube(Vector2Int startPos, Vector2Int dir)
    {
        Vector2Int target = startPos;
        CellType cubeType = logicGrid[startPos.x, startPos.y];
        Transform cubeTransform = visualGrid[startPos.x, startPos.y];

        while (true)
        {
            Vector2Int next = target + dir;
            if (!IsInside(next)) break;

            CellType nextType = logicGrid[next.x, next.y];

            if (nextType == CellType.Empty)
            {
                target = next;
            }
            else if ((nextType == CellType.Spike || nextType == CellType.BlueCube) && cubeType == CellType.Cube)
            {
                Vector2Int jumpPos = next + dir;
                if (IsInside(jumpPos) && logicGrid[jumpPos.x, jumpPos.y] == CellType.Empty)
                {
                    jumpSound.Play();
                    target = jumpPos;
                }
                else break;
            }
            else break; 
        }

        if (target != startPos)
        {
            logicGrid[startPos.x, startPos.y] = CellType.Empty;
            visualGrid[startPos.x, startPos.y] = null;

            logicGrid[target.x, target.y] = cubeType;
            visualGrid[target.x, target.y] = cubeTransform;
            whooshSound.Play();
            cubeTransform.DOMove(new Vector3(target.x, target.y, 0), 0.75f).SetEase(Ease.OutCubic);
        }
    }

    private bool IsInside(Vector2Int p) => 
           p.x >= 0 && p.x < sizeByX 
        && p.y >= 0 && p.y < sizeByY;




}
