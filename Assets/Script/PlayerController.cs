using UnityEngine;
using System.Collections.Generic;

enum PlayerState
{
    None,
    Falling,
    MovingLeft,
    MovingRight
}

enum Level
{
    Level1 = 0,
    Level2 = 3,
    Level3 = 6,
    Level4 = 9,
    Level5 = 12,
    Level6 = 15
}

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance {get; private set;}

    [SerializeField] private GameObject _player;
    private GameObject player;

    [Space(10)]
    [SerializeField] private float defaultFallSpeed;
    [SerializeField] private float defaultMoveSpeed;

    private float fallSpeed = 0;
    private float moveSpeed = 0;

    private int currentLane;
    private int targetLane;

    private PlayerState state = PlayerState.Falling;
    private Level level = Level.Level1;

    private MapManager map;
    private MapData data;

    private int lastHeight = -1;

    // ゴール判定
    private float goalY;
    private bool isGoal = false;

    // ゴールオブジェクト
    [Space(10)]
    [SerializeField] private GameObject goalPrefab;
    public List<GameObject> hitObj = new List<GameObject>();
    private float goalObjY;

    // ゴール回数
    [Space(10)]
    public int goalScore = 0;
    [SerializeField] private int scoreMultiplier;

    // ゴール作成
    private int goalCount = 2;
    [Space(10)]
    [SerializeField] private List<int> goalLanes = new List<int>();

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

    // 初期一の定義
    private void Start()
    {
        map = MapManager.Instance;
        data  = MapData.Instance;

        // ゴールのY座標の設定
        goalY = -data.maxHeight * data.heightSpacing - 0.3f;
        goalObjY = goalY - 0.2f;

        // ゲームのリセット
        Reset();

        // 初期位置
        currentLane = Random.Range(0,  data.laneCount);
        Vector2 pos = new Vector2(currentLane * data.laneSpacing, 0.6f);
        player = Instantiate(_player, pos, Quaternion.identity);

        Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");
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

        for(int i = 0; i < goalLanes.Count; i++)
        {
            GameObject obj = Instantiate(goalPrefab, 
                        new Vector2(goalLanes[i] * data.laneSpacing, goalObjY), 
                        Quaternion.identity);
            hitObj.Add(obj);
        }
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

            goalScore += 1;

            LevelChange();
        }
        else
        {
            Debug.Log("ハズレ！");

            GameManager.Instance.gameState = GameState.Start;
        }

        Invoke(nameof(Break), 0.5f);
        Invoke(nameof(Restart), 1.5f);
        state = PlayerState.None;
    }

    private void Break()
    {
        Destroy(player);
    }

    // プレイヤーのリスタート
    private void Restart()
    {
        // 再生成
        currentLane = Random.Range(0, data.laneCount);
        Vector2 pos = new Vector2(currentLane * data.laneSpacing, 0.6f);
        player = Instantiate(_player, pos, Quaternion.identity);

        state = PlayerState.Falling;
        isGoal = false;
        lastHeight = -1;
    }

    public void Reset()
    {
        // 速度値のリセット
        fallSpeed = defaultFallSpeed;
        moveSpeed = defaultMoveSpeed;

        // スコアのリセット
        goalScore = 0;

        for(int i = hitObj.Count - 1; i >= 0; i--)
        {
            Destroy(hitObj[i]);
            hitObj.Remove(hitObj[i]);
        }

        //ゴール作成
        CreateGoal();
    }

    // 難易度の変更
    private void LevelChange()
    {
        if(goalScore % scoreMultiplier == 0 && level < Level.Level6)
        {
            // 現在の難易度の数値にscoreMultiplier(3)を足して、新しい難易度にキャストする
            int nextGoalScore = (int)level + scoreMultiplier;
            level = (Level)nextGoalScore;
        }

        switch (level)
        {
            case Level.Level1:
                fallSpeed = defaultFallSpeed;
                moveSpeed = defaultMoveSpeed;

                Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");

                break;

            case Level.Level2:
                fallSpeed = defaultFallSpeed * 1.3f;
                moveSpeed = defaultMoveSpeed * 1.3f;

                Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");

                break;

            case Level.Level3:
                fallSpeed = defaultFallSpeed * 1.6f;
                moveSpeed = defaultMoveSpeed * 1.6f;

                Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");

                break;

            case Level.Level4:
                fallSpeed = defaultFallSpeed * 1.9f;
                moveSpeed = defaultMoveSpeed * 1.9f;
                
                Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");

                break;

            case Level.Level5:
                fallSpeed = defaultFallSpeed * 2.2f;
                moveSpeed = defaultMoveSpeed * 2.2f;

                Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");

                break;

            case Level.Level6:
                fallSpeed = defaultFallSpeed * 2.5f;
                moveSpeed = defaultMoveSpeed * 2.5f;

                Debug.Log($"難易度が上がりました！ 現在の速度値: {fallSpeed}");

                break;
        }
    }
}
