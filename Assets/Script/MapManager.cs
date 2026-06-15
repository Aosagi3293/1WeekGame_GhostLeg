using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Bridge
{
    public int leftLane;
    public int height;
}

public class MapManager : MonoBehaviour
{
    public static MapManager Instance {get; private set;}

    // ラインの数
    private int laneCount;
    // 高さの数
    private int maxHeight;

    // ライン幅
    private float laneSpacing;
    private float heightSpacing;

    // 仮ラインの幅を設定
    private float startWidth;
    private float endWidth;

    // プレハブ
    private GameObject lanePrefab;
    private GameObject bridgePrefab;

    private MapData data;

    [Space(10), Header("[MapObjList]")]
    public List<GameObject> mapObj = new List<GameObject>();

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
        data = MapData.Instance;

        laneCount = data.laneCount;
        maxHeight = data.maxHeight;

        laneSpacing = data.laneSpacing;
        heightSpacing = data.heightSpacing;

        startWidth = data.startWidth;
        endWidth = data.endWidth;

        lanePrefab = data.LanePrefab;
        bridgePrefab = data.BridgePrefab;

        Debug.Log(Traverse(0));
    }

    // ゲームリセット
    public void Reset()
    {
        bridges.Clear();
        for(int i = mapObj.Count - 1; i >= 0; i--)
        {
            Destroy(mapObj[i]);
            mapObj.Remove(mapObj[i]);
        }

        bridges.Add(new Bridge { leftLane = 0, height = 7 });
        bridges.Add(new Bridge { leftLane = 1, height = 4 });
        bridges.Add(new Bridge { leftLane = 2, height = 5 });
        bridges.Add(new Bridge { leftLane = 3, height = 2 });

        DrawLineRenderer();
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
            // 既に同じ高さ且つ同じレーンにブリッジある
            // または存在しないレーン
            // 高さがレーンからはみ出ない
            // 上記を満たすならfalse
            if (-b.height == height &&
            (b.leftLane == lane || b.leftLane == lane - 1) ||
            lane < 0 || laneCount - 2 < lane ||
            -height < 0 || data.maxHeight < -height)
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

    // 線の描画(ゲーム用)
    private void DrawLineRenderer()
    {
        // ラインの描画
        for (int i = 0; i < laneCount; i++)
        {
            // ラインのプレハブを生成
            GameObject lane = Instantiate(lanePrefab, new Vector2(i * laneSpacing, 0), Quaternion.identity);
            mapObj.Add(lane);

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
            GameObject bridge = Instantiate(bridgePrefab, new Vector2(b.leftLane * laneSpacing, b.height * heightSpacing), Quaternion.identity);
            mapObj.Add(bridge);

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

    // ブリッジの追加配置のロジック
    public void TryCreateBridge(Vector2 start, Vector2 end)
    {
        int startLane = Mathf.RoundToInt(start.x / laneSpacing);
        int endLane = Mathf.RoundToInt(end.x / laneSpacing);

        int height = Mathf.RoundToInt(start.y / heightSpacing);

        // 隣接してるかチェック
        if (Mathf.Abs(startLane - endLane) == 1)
        {
            int leftLane = Mathf.Min(startLane, endLane);

            if (CanPlaceBridge(leftLane, height))
            {
                Bridge b = new Bridge { leftLane = leftLane, height = -height };
                MapManager.Instance.bridges.Add(b);

                DrawSingleBridge(b);
            }
        }
    }

    // ブリッジの追加描画
    public void DrawSingleBridge(Bridge b)
    {
        GameObject line = Instantiate(bridgePrefab, transform);
        mapObj.Add(line);

        LineRenderer lr = line.GetComponent<LineRenderer>();

        Vector2 start = GetPosition(b.leftLane, b.height);
        Vector2 end   = GetPosition(b.leftLane + 1, b.height);

        lr.SetPosition(0, start);
        lr.SetPosition(1, end);

        // ラインの幅を設定
        lr.startWidth = startWidth;
        lr.endWidth = endWidth;
    }

    // ブリッジとプレイヤーの高さを比較
    public bool HasBridge(int lane, int height)
    {
        foreach (var b in bridges)
        {
            if (b.height == height)
            {
                if (b.leftLane == lane) return true;
            }
        }
        return false;
    }
}
