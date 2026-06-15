using UnityEngine;
using UnityEngine.UIElements;

public class TileUI : MonoBehaviour
{
    public static TileUI Instance {get; private set;}

    private VisualElement root;
    private Button startButton;
    private Label startText;
    private Label resultText;

    [SerializeField] private float minOpacity = 0.2f; // 最も透明なときの値
    [SerializeField] private float maxOpacity = 1.0f; // 最も不透明なときの値
    [SerializeField] private float speed = 1.0f;      // 点滅のスピード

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

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        startButton = root.Q<Button>("StartButton");
        startText = root.Q<Label>("Start_Text");
        resultText = root.Q<Label>("Result_Text");

        startButton.clicked += () => TitleManager.Instance.SetActive(false);
    }

    private void Update()
    {
        if (startText == null) return;

        // Mathf.PingPongで 0 から「差分」の間を往復する値を計算
        float range = maxOpacity - minOpacity;
        float pingPong = Mathf.PingPong(Time.time * speed, range);

        // 最小値（minOpacity）を足して、目標の透明度にする
        startText.style.opacity = minOpacity + pingPong;
    }

    public void ResultUpdate()
    {
        resultText.text = "前回スコア：" + PlayerController.Instance.goalScore;
    }
}
