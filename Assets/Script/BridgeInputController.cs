using UnityEngine;
using UnityEngine.InputSystem;

public class BridgeInputController : MonoBehaviour
{
    public static BridgeInputController Instance {get; private set;}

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

    // ブリッジのプレビュー用
    private LineRenderer previewLine;
    private bool isDragging = false;
    private Vector2 startWorldPos;

    // プレハブ
    private GameObject bridgePrefab;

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

    private void Start()
    {
        laneCount = MapData.Instance.laneCount;
        maxHeight = MapData.Instance.maxHeight;

        laneSpacing = MapData.Instance.laneSpacing;
        heightSpacing = MapData.Instance.heightSpacing;

        startWidth = MapData.Instance.startWidth;
        endWidth = MapData.Instance.endWidth;

        bridgePrefab = MapData.Instance.BridgePrefab;


    }

    // ブリッジの追加配置
    private void Update()
    {
        var mouse = Mouse.current;

        if (IsPointerDown())
        {
            isDragging = true;
            startWorldPos = Camera.main.ScreenToWorldPoint(GetPointerPosition());
            CreatePreviewLine();
        }

        if (isDragging && IsPointerHeld())
        {
            Vector2 currentPos = Camera.main.ScreenToWorldPoint(GetPointerPosition());
            previewLine.SetPosition(0, startWorldPos);
            previewLine.SetPosition(1, currentPos);

            // ラインの幅を設定
            previewLine.startWidth = startWidth;
            previewLine.endWidth = endWidth;
        }

        if (isDragging && IsPointerUp())
        {
            isDragging = false;

            Vector2 endPos = Camera.main.ScreenToWorldPoint(GetPointerPosition());

            MapManager.Instance.TryCreateBridge(startWorldPos, endPos);

            Destroy(previewLine.gameObject);
        }
    }
    
    // ブリッジのプレビュー用のラインを作成
    private void CreatePreviewLine()
    {
        GameObject line = Instantiate(bridgePrefab);
        previewLine = line.GetComponent<LineRenderer>();
    }

    // マウスやタッチの位置を取得
    private Vector2 GetPointerPosition()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            return Touchscreen.current.primaryTouch.position.ReadValue();
        }
        else if (Mouse.current != null)
        {
            return Mouse.current.position.ReadValue();
        }

        return Vector2.zero;
    }

    // マウスやタッチの押下を判定
    private bool IsPointerDown()
    {
        if (Touchscreen.current != null)
            return Touchscreen.current.primaryTouch.press.wasPressedThisFrame;

        if (Mouse.current != null)
            return Mouse.current.leftButton.wasPressedThisFrame;

        return false;
    }

    // マウスやタッチの離上を判定
    private bool IsPointerUp()
    {
        if (Touchscreen.current != null)
            return Touchscreen.current.primaryTouch.press.wasReleasedThisFrame;

        if (Mouse.current != null)
            return Mouse.current.leftButton.wasReleasedThisFrame;

        return false;
    }

    // マウスやタッチの押下継続を判定
    private bool IsPointerHeld()
    {
        if (Touchscreen.current != null)
            return Touchscreen.current.primaryTouch.press.isPressed;

        if (Mouse.current != null)
            return Mouse.current.leftButton.isPressed;

        return false;
    }
}
