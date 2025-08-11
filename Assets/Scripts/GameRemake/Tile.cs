using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class Tile : MonoBehaviour
{
    [SerializeField] private LayerMask tileLayerMask;
    [SerializeField] private string tileType; 
    public string TileType=>tileType;

    private List<Tile> tilesOnTop = new List<Tile>(); 
    public event Action<Tile> OnTap;
    public bool isOnBoard = true;
    public bool isInteractabale;
    private Vector3 initialPos;


    void Start()
    {
        initialPos = transform.position;
        isInteractabale = tilesOnTop.Count == 0;
    }

    public void Tap()
    {
         OnTap?.Invoke(this);
        
    }
   

    private void OnTileOnTopTap(Tile tile)
    {
        tilesOnTop.Remove(tile);
        tile.OnTap-=OnTileOnTopTap;
        CheckIsInteractable();
    }    

    public void AddTileOnTop(Tile tile)
    {
        tilesOnTop.Add(tile);
        tile.OnTap += OnTileOnTopTap;
        
    }

    private void UpdateVisual()
    {
        Color targetColor = isInteractabale ? Color.white : Color.gray;

        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
        foreach (var sr in renderers)
            sr.color = targetColor;
    }


    public void CheckTilesOnTop()
    {
        tilesOnTop.Clear();

        SortingGroup myGroup = GetComponent<SortingGroup>();
        Collider2D myCollider = GetComponent<Collider2D>();
        if (myGroup == null || myCollider == null) return;

        Vector2 boxCenter = myCollider.bounds.center;
        Vector2 boxSize = myCollider.bounds.size;

        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f, tileLayerMask);

        foreach (Collider2D hit in hits)
        {
            if (hit == myCollider) continue;

            Tile otherTile = hit.GetComponent<Tile>();
            if (otherTile == null) continue;

            SortingGroup otherGroup = otherTile.GetComponent<SortingGroup>();
            if (otherGroup == null) continue;

            if (otherGroup.sortingOrder > myGroup.sortingOrder)
            {
                AddTileOnTop(otherTile);
            }
        }

        CheckIsInteractable();
    }
    public void CheckIsInteractable()
    {
        isInteractabale = tilesOnTop.Count == 0;
        UpdateVisual();
    }    
    public void MoveTo(Vector3 targetPosition, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(MoveCoroutine(targetPosition, duration));
    }

    private IEnumerator MoveCoroutine(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position;
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(timeElapsed / duration);
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        transform.position = targetPosition;
    }

    public void DestroyTile(float duration = 0.2f)
    {
        StartCoroutine(DestroyTileCoroutine(duration));
    }

    private IEnumerator DestroyTileCoroutine(float duration)
    {
        Vector3 initialScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);
            yield return null;
        }

        Destroy(gameObject);
    }

    public void Move2InitialPos(float duration)
    {
        MoveTo(initialPos,duration);
        CheckTileOnBottom();
    } 
    
    private void CheckTileOnBottom()
    {
        SortingGroup myGroup = GetComponent<SortingGroup>();
        Collider2D myCollider = GetComponent<Collider2D>();
        if (myGroup == null || myCollider == null) return;

        Vector2 boxSize = myCollider.bounds.size;

        Collider2D[] hits = Physics2D.OverlapBoxAll(initialPos, boxSize, 0f, tileLayerMask);

        foreach (Collider2D hit in hits)
        {
            if (hit == myCollider) continue;

            Tile otherTile = hit.GetComponent<Tile>();
            if (otherTile == null) continue;

            SortingGroup otherGroup = otherTile.GetComponent<SortingGroup>();
            if (otherGroup == null) continue;

            if (otherGroup.sortingOrder < myGroup.sortingOrder)
            {
                otherTile.AddTileOnTop(this);
                otherTile.CheckIsInteractable();
            }
            else
            {
                AddTileOnTop(otherTile);
                
            }    
        }
        CheckIsInteractable();
    }    


}
