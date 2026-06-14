using UnityEngine;
using System.Collections.Generic;

enum PlayerState
{
    None,
    Falling,
    MovingLeft,
    MovingRight
}

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject _player;
    private GameObject player;

    public float fallSpeed = 2f;
    public float moveSpeed = 4f;

    private int currentLane;
    private int targetLane;

    private PlayerState state = PlayerState.Falling;

    private MapManager map;
    private MapData data;

    private int lastHeight = -1;

    // ゴール判定
    private float goalY;
    private bool isGoal = false;

    private int goalCount = 2;
    [SerializeField] private List<int> goalLanes = new List<int>();

    // 初期一の定義
    private void Start()
    {
        map = MapManager.Instance;
        data  = MapData.Instance;

        // 初期位置
        currentLane = Random.Range(0,  data.laneCount);
        Vector2 pos = new Vector2(currentLane * data.laneSpacing, 0);
        player = Instantiate(_player, pos, Quaternion.identity);

        // ゴールのY座標の設定
        goalY = -data.maxHeight * data.heightSpacing - 0.3f;

        CreateGoal();
    }

    // ゴールを２つ配置
    private void CreateGoal()
    {
        // リストの要素を作成
        for(int i = 0; i < data.laneCount; i++)
        {
            goalLanes.Add(i);
        }

        // リストのシャッフル
        for(var i = goalLanes.Count - 1; i > 0; i--)
        {
            var j = Random.Range(0, i + 1);

            // i番目とj番目の要素を交換する
            var tmp = goalLanes[i];
            goalLanes[i] = goalLanes[j];
            goalLanes[j] = tmp;
        }

        // リストの要素を減らす
        if (goalLanes.Count > goalCount)
        {
            goalLanes.RemoveRange(goalCount, goalLanes.Count - goalCount);
        }

        Debug.Log("当たりのレーンは " + " 【" + goalLanes[0] + "】");
        Debug.Log("当たりのレーンは " + " 【" + goalLanes[1] + "】");
    }

    // プレイヤーの状態管理
    private void Update()
    {
        switch (state)
        {
            case PlayerState.None:
                // 停止用

                break;

            case PlayerState.Falling:
                Fall();
                CheckBridge();
                break;

            case PlayerState.MovingLeft:
            case PlayerState.MovingRight:
                MoveHorizontal();
                break;
        }

        // ゴールしたかの処理
        if (!isGoal && player.transform.position.y <= goalY)
        {
            isGoal = true;
            CheckResult();
        }
    }

    // 下に降りる処理
    private void Fall()
    {
        player.transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    // 現在の高さにブリッジがあるか確認
    private void CheckBridge()
    {
        int height = Mathf.RoundToInt(-player.transform.position.y / data.heightSpacing);

        // 右に行く橋
        if (map.HasBridge(currentLane, height))
        {
            if (height == lastHeight) return;
            lastHeight = height;

            targetLane = currentLane + 1;
            state = PlayerState.MovingRight;
        }
        // 左に行く橋
        else if (map.HasBridge(currentLane - 1, height))
        {
            if (height == lastHeight) return;
            lastHeight = height;

            targetLane = currentLane - 1;
            state = PlayerState.MovingLeft;
        }
    }

    // 横移動を行う処理
    private void MoveHorizontal()
    {
        Vector3 targetPos = map.GetPosition(targetLane, GetCurrentHeight());

        // 横移動
        player.transform.position = Vector3.MoveTowards(
            player.transform.position,
            new Vector3(targetPos.x, player.transform.position.y, 0),
            moveSpeed * Time.deltaTime
        );

        // 到達したら
        if (Mathf.Abs(player.transform.position.x - targetPos.x) < 0.01f)
        {
            currentLane = targetLane;
            state = PlayerState.Falling;
        }
    }

    // 現在の高さを返す関数
    private int GetCurrentHeight()
    {
        return Mathf.RoundToInt(-player.transform.position.y / data.heightSpacing);
    }

    // 当たり、ハズレの判定
    private void CheckResult()
    {
        if (goalLanes.Contains(currentLane))
        {
            Debug.Log("当たり！");
        }
        else
        {
            Debug.Log("ハズレ！");
        }

        Invoke(nameof(Blake), 0.5f);
        Invoke(nameof(Restart), 1.5f);
        state = PlayerState.None;
    }

    private void Blake()
    {
        Destroy(player);

    }

    // プレイヤーのリセット
    private void Restart()
    {
        // 再生成
        currentLane = Random.Range(0, data.laneCount);
        Vector2 pos = new Vector2(currentLane * data.laneSpacing, 0);
        player = Instantiate(_player, pos, Quaternion.identity);

        state = PlayerState.Falling;
        isGoal = false;
        lastHeight = -1;
    }
}
