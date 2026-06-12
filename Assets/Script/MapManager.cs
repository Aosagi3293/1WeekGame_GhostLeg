using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

[System.Serializable]
public class Bridge
{
    public int leftLane;
    public int height;
}

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;

    [Space(10)]
    // ラインの数
    private int laneCount = 5;
    // 高さの数
    private int maxHeight = 20;

    [Space(10)]
    // ライン幅
    private float laneSpacing = 0.8f;
    private float heightSpacing = 0.4f;

    // ブリッジのプレビュー用
    private LineRenderer previewLine;
    private bool isDragging = false;
    private Vector2 startWorldPos;

    [Space(10), Header("[Prefabs]")]
    [SerializeField] private GameObject lanePrefab;
    [SerializeField] private GameObject bridgePrefab;

    [Space(10), Header("[BridgesData]")]
    public List<Bridge> bridges = new List<Bridge>();

    // シングルトンの実装
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 初期配置
    private void Start()
    {
        bridges.Add(new Bridge { leftLane = 1, height = 4 });
        bridges.Add(new Bridge { leftLane = 2, height = 5 });

        DrawLineRenderer();

        Debug.Log(Traverse(0));
    }

    // ブリッジの追加配置
    private void Update()
    {
        var mouse = Mouse.current;

        // 押した瞬間
        if (mouse.leftButton.wasPressedThisFrame)
        {
            isDragging = true;

            startWorldPos = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());

            CreatePreviewLine();
        }

        // ドラッグ中
        if (isDragging && mouse.leftButton.isPressed)
        {
            Vector2 currentPos = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());

            previewLine.SetPosition(0, startWorldPos);
            previewLine.SetPosition(1, currentPos);

            // ラインの幅を設定
            previewLine.startWidth = 0.1f;
            previewLine.endWidth = 0.1f;
        }

        // 離した瞬間
        if (isDragging && mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;

            Vector2 endPos = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());

            TryCreateBridge(startWorldPos, endPos);

            Destroy(previewLine.gameObject);
        }
    }

    // 指定したラインからスタートして、最終的なラインを返す。
    public int Traverse(int startLane)
    {
        int currentLane = startLane;

        for(int h = 0; h < maxHeight; h++)
        {
            foreach(var b in bridges)
            {
                if(b.height == h)
                {
                    if(b.leftLane == currentLane)
                    {
                        currentLane++;
                    }
                    else if(b.leftLane == currentLane - 1)
                    {
                        currentLane--;
                    }
                }
            }
        }

        return currentLane;
    }

    // ブリッジを配置できるかのチェック
    public bool CanPlaceBridge(int lane, int height)
    {
        foreach (var b in bridges)
        {
            if (-b.height == height &&
            (b.leftLane == lane || b.leftLane == lane - 1))
            {
                return false;
            }
        }
        
        return true;
    }

    // ブリッジの座標計算
    public Vector2 GetPosition(int lane, int height)
    {
        return new Vector2(
            lane * laneSpacing,
            -height * heightSpacing
        );
    }

    // 線の描画(デバッグ用)
    private void OnDrawGizmos()
    {
        // ラインの描画
        for (int i = 0; i < laneCount; i++)
        {
            Gizmos.DrawLine(
                new Vector2(i * laneSpacing, 0),
                new Vector2(i * laneSpacing, -maxHeight * heightSpacing)
            );
        }

        // ブリッジの描画
        foreach(var b in bridges)
        {
            Gizmos.DrawLine(
                new Vector2(b.leftLane * laneSpacing, -b.height * heightSpacing),
                new Vector2((b.leftLane + 1) * laneSpacing, -b.height * heightSpacing)
            );
        }
    }

    // 線の描画(ゲーム用)
    private void DrawLineRenderer()
    {
        // ラインの描画
        for (int i = 0; i < laneCount; i++)
        {
            // ラインのプレハブを生成
            GameObject lane = Instantiate(lanePrefab, new Vector2(i * laneSpacing, 0), Quaternion.identity);

            LineRenderer lineRenderer = lane.GetComponent<LineRenderer>();

            // ラインの開始点と終了点を設定
            Vector2 startPoint = new Vector2(i * laneSpacing, 0);
            Vector2 endPoint = new Vector2(i * laneSpacing, -maxHeight * heightSpacing);

            // LineRendererに座標を設定
            lineRenderer.SetPosition(0, startPoint);
            lineRenderer.SetPosition(1, endPoint);

            // ラインの幅を設定
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
        }

        // ブリッジの描画
        foreach(var b in bridges)
        {
            // ラインのプレハブを生成
            GameObject bridge = Instantiate(lanePrefab, new Vector2(b.leftLane * laneSpacing, b.height * heightSpacing), Quaternion.identity);

            LineRenderer lineRenderer = bridge.GetComponent<LineRenderer>();

            // ラインの開始点と終了点を設定
            Vector2 startPoint = new Vector2(b.leftLane * laneSpacing, -b.height * heightSpacing);
            Vector2 endPoint = new Vector2((b.leftLane + 1) * laneSpacing, -b.height * heightSpacing);

            // LineRendererに座標を設定
            lineRenderer.SetPosition(0, startPoint);
            lineRenderer.SetPosition(1, endPoint);

            // ラインの幅を設定
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
        }
    }

    // ブリッジのプレビュー用のラインを作成
    private void CreatePreviewLine()
    {
        GameObject line = Instantiate(bridgePrefab);
        previewLine = line.GetComponent<LineRenderer>();
    }

    // ブリッジの追加配置のロジック
    private void TryCreateBridge(Vector2 start, Vector2 end)
    {
        int startLane = Mathf.RoundToInt(start.x / laneSpacing);
        int endLane   = Mathf.RoundToInt(end.x / laneSpacing);

        int height = Mathf.RoundToInt(start.y / heightSpacing);

        // 隣接してるかチェック
        if (Mathf.Abs(startLane - endLane) == 1)
        {
            int leftLane = Mathf.Min(startLane, endLane);

            if (CanPlaceBridge(leftLane, height))
            {
                Bridge b = new Bridge { leftLane = leftLane, height = -height };
                bridges.Add(b);

                DrawSingleBridge(b);
            }
        }
    }

    // ブリッジの追加描画
    private void DrawSingleBridge(Bridge b)
    {
        GameObject line = Instantiate(bridgePrefab, transform);
        LineRenderer lr = line.GetComponent<LineRenderer>();

        Vector2 start = GetPosition(b.leftLane, b.height);
        Vector2 end   = GetPosition(b.leftLane + 1, b.height);

        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        // ラインの幅を設定
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;
    }
}
