using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class MapGizmos : MonoBehaviour
{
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

    private Bridge bridges;

    // 線の描画(デバッグ用)
    private void OnDrawGizmos()
    {
        laneCount = MapData.Instance.laneCount;
        maxHeight = MapData.Instance.maxHeight;

        laneSpacing = MapData.Instance.laneSpacing;
        heightSpacing = MapData.Instance.heightSpacing;

        // ラインの描画
        for (int i = 0; i < laneCount; i++)
        {
            Gizmos.DrawLine(
                new Vector2(i * laneSpacing, 0),
                new Vector2(i * laneSpacing, -maxHeight * heightSpacing)
            );
        }

        // ブリッジの描画
        foreach(var b in MapManager.Instance.bridges)
        {
            Gizmos.DrawLine(
                new Vector2(b.leftLane * laneSpacing, -b.height * heightSpacing),
                new Vector2((b.leftLane + 1) * laneSpacing, -b.height * heightSpacing)
            );
        }
    }
}
