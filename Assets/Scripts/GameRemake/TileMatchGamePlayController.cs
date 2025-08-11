using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileMatchGamePlayController : MonoBehaviour
{

    [SerializeField] private PosRecorder recorder;
    [SerializeField] private List<Transform> cells = new List<Transform>();
    [SerializeField] private float moveDuration = 0.2f;
    [SerializeField] private float clearTripleDuration = 0.2f;


    private List<Tile> bottomTiles = new List<Tile>();

    private List<Tile> allTiles = new List<Tile>();

    [SerializeField] private LayerMask tileLayerMask;

    private bool isPlay=false;


    private void Start()
    {
        TileMatchGameManager.Instance.OnPlay += OnPlayGame;
        TileMatchGameManager.Instance.OnGameOver += OnStopGame;
        TileMatchGameManager.Instance.OnWin += OnStopGame;
        LoadTilesFromChildren();
        CalculateTileOverlaps();
        
    }

    private void Update()
    {
        if (!isPlay) return;
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            CheckTile(mousePos);
        }
    }

    private IEnumerator AutoWinCoroutine()
    {
        int i = 0;
        for (i = 0; i < recorder.record.winPosList.Count; i++)
        {

            yield return new WaitForSeconds(0.5f);
            CheckTile(recorder.record.winPosList[i]);

        }
    }

    private IEnumerator AutoLoseCoroutine()
    {
        int i = 0;
        for (i = 0; i < recorder.record.losePosList.Count; i++)
        {

            yield return new WaitForSeconds(0.5f);
            CheckTile(recorder.record.losePosList[i]);

        }
    }

    private void CheckTile(Vector2 pos)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(pos, tileLayerMask);

        foreach (Collider2D hit in hits)
        {
            Tile tile = hit.GetComponent<Tile>();
            if (tile != null && tile.isInteractabale)
            {
                if (TileMatchGameManager.Instance.Mode == TileMatchGameManager.gameMode.NORMAL)
                {
                    recorder.tempPosList.Add(pos);
                }
                PlaceTile(tile);
                return;
            }
        }
    }    

    private void OnPlayGame(TileMatchGameManager.gameMode gameMode)
    {
        recorder.tempPosList.Clear();

        if (gameMode == TileMatchGameManager.gameMode.AUTOWIN)
        {
            StartCoroutine(AutoWinCoroutine());

        }
        else if (gameMode == TileMatchGameManager.gameMode.AUTOLOSE)
        {
            StartCoroutine(AutoLoseCoroutine());

        }
        else
        {
            isPlay = true;
        }
    }
    private void OnStopGame()
    {
        isPlay = false;
    }

    private void LoadTilesFromChildren()
    {
        allTiles.Clear();

        foreach (Transform child in transform)
        {
            Tile tile = child.GetComponent<Tile>();
            if (tile != null)
            {
                allTiles.Add(tile);
            }
        }

    }

    private void CalculateTileOverlaps()
    {
        foreach (Tile tile in allTiles)
        {
            tile.CheckTilesOnTop();
        }
    }

    public void PlaceTile(Tile tile)
    {
        if (tile.isOnBoard)
        {

            if (bottomTiles.Count < cells.Count)
            {
                
                tile.isOnBoard = false;
                tile.Tap();
                StartCoroutine(PlaceTileSequence(tile));
                if (TileMatchGameManager.Instance.Mode != TileMatchGameManager.gameMode.TIMEATTACK)
                {
                    tile.isInteractabale = false;
                }
            }
        }
        else
        {
            if(TileMatchGameManager.Instance.Mode == TileMatchGameManager.gameMode.TIMEATTACK)
            {
                tile.isOnBoard=true;
                PlaceTileToInitialPos(tile);
            }    
        }    
    }

    private void PlaceTileToInitialPos(Tile tile)
    {
        bottomTiles.Remove(tile);
        tile.Move2InitialPos(moveDuration);

        RepositionBottomTiles();


    }
    private IEnumerator PlaceTileSequence(Tile tile)
    {
        int insertIndex = bottomTiles.FindLastIndex(t => t.TileType == tile.TileType) + 1;
        if (insertIndex == 0) insertIndex = bottomTiles.Count;
        bottomTiles.Insert(insertIndex, tile);

        RepositionBottomTiles();

        yield return new WaitForSeconds(moveDuration);

        RemoveTriples();

        yield return new WaitForSeconds(clearTripleDuration);

        if (allTiles.Count == 0)
        {
            TileMatchGameManager.Instance.Win();
            SavePositions(true);
        }

        RepositionBottomTiles();


    }
    private void RemoveTriples()
    {
        bool didRemove;
        do
        {
            didRemove = false;

            for (int i = 0; i <= bottomTiles.Count - 3; i++)
            {
                string type = bottomTiles[i].TileType;
                if (bottomTiles[i + 1].TileType == type &&
                    bottomTiles[i + 2].TileType == type)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        allTiles.Remove(bottomTiles[i]);
                        bottomTiles[i].DestroyTile(clearTripleDuration);
                        bottomTiles.RemoveAt(i);
                    }

                    didRemove = true;
                    break;
                }
            }

        } while (didRemove);
        if (bottomTiles.Count >= cells.Count && TileMatchGameManager.Instance.Mode != TileMatchGameManager.gameMode.TIMEATTACK)
        {
            TileMatchGameManager.Instance.GameOver();
            SavePositions(false);
        }

    }

    private void RepositionBottomTiles()
    {
        int maxCells = cells.Count;
        for (int i = 0; i < bottomTiles.Count; i++)
        {
            int cellIdx = Mathf.Min(i, maxCells - 1);
            bottomTiles[i].MoveTo(cells[cellIdx].position, moveDuration);
        }
    }

    private void SavePositions(bool isWin)
    {
#if UNITY_EDITOR
        if (TileMatchGameManager.Instance.Mode == TileMatchGameManager.gameMode.NORMAL)
        {
            if (isWin)
                recorder.record.winPosList = new List<Vector2>(recorder.tempPosList);
            else
                recorder.record.losePosList = new List<Vector2>(recorder.tempPosList);

            UnityEditor.EditorUtility.SetDirty(recorder.record); 
        }
#endif
        recorder.tempPosList.Clear();
    }


}
