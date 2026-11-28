using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CustomArenaGenerator : MonoBehaviour
{
    [System.Serializable]
    public class BlockConfig
    {
        public string name = "Block";
        public Vector3 localPosition = Vector3.zero;
        public Vector3 size = new Vector3(3f, 1f, 3f);
        public Material customMaterial; // 若為空則使用 defaultBlockMaterial
    }

    [Header("場地主體設定")]
    [SerializeField] private Vector2 arenaSize = new Vector2(40f, 60f);
    [SerializeField] private float floorThickness = 1f;
    [SerializeField] private bool generateWalls = true;
    [SerializeField] private float wallHeight = 5f;
    [SerializeField] private float wallThickness = 1f;

    [Header("【自訂場景方塊清單 (掩體 / 跳台)】")]
    [SerializeField] private List<BlockConfig> blocks = new List<BlockConfig>()
    {
        // 掩體範例：較厚、貼地，阻擋彈幕
        new BlockConfig { name = "Cover_Left", localPosition = new Vector3(-6f, 1.5f, 6f), size = new Vector3(4f, 3f, 1.5f) },
        new BlockConfig { name = "Cover_Right", localPosition = new Vector3(6f, 1.5f, 6f), size = new Vector3(4f, 3f, 1.5f) },
        
        // 跑酷跳台範例：不同高度階梯，供玩家起跳墊腳
        new BlockConfig { name = "Platform_Step1", localPosition = new Vector3(-12f, 1.2f, -4f), size = new Vector3(3f, 0.6f, 3f) },
        new BlockConfig { name = "Platform_Step2", localPosition = new Vector3(-12f, 2.8f, 2f), size = new Vector3(3f, 0.6f, 3f) },
        new BlockConfig { name = "Platform_High", localPosition = new Vector3(-8f, 4.5f, 8f), size = new Vector3(4f, 0.6f, 4f) }
    };

    [Header("預設材質與圖層")]
    [SerializeField] private Material defaultFloorMaterial;
    [SerializeField] private Material defaultBlockMaterial;
    [SerializeField] private string groundLayerName = "Ground";

    private const string ContainerName = "Generated_Custom_Arena";

    [ContextMenu("一鍵生成場景 (Generate Arena)")]
    public void GenerateArena()
    {
        ClearArena();

        int groundLayer = LayerMask.NameToLayer(groundLayerName);
        if (groundLayer == -1) groundLayer = 0;

        GameObject container = new GameObject(ContainerName);
        container.transform.SetParent(transform, false);

        // 1. 生成地面
        CreateFloor(container.transform, groundLayer);

        // 2. 生成外圍圍牆
        if (generateWalls)
        {
            CreateWalls(container.transform, groundLayer);
        }

        // 3. 逐一讀取清單生成個別方塊 (統一掛載 Obstacle Tag 與 Ground Layer)
        GameObject blocksRoot = new GameObject("Custom_Blocks");
        blocksRoot.transform.SetParent(container.transform, false);

        foreach (var b in blocks)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = b.name;
            obj.tag = "Obstacle";  // 彈幕撞到會銷毀、障礙物不被推動
            obj.layer = groundLayer; // 設為 Ground，角色能起跳著地
            obj.transform.SetParent(blocksRoot.transform, false);
            obj.transform.localPosition = b.localPosition;
            obj.transform.localScale = b.size;

            Material mat = b.customMaterial != null ? b.customMaterial : defaultBlockMaterial;
            if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
        }

        Debug.Log("<color=green>[CustomArenaGenerator] 場景方塊生成完成！</color>");
    }

    [ContextMenu("清空生成的場景 (Clear Arena)")]
    public void ClearArena()
    {
        Transform existing = transform.Find(ContainerName);
        if (existing != null)
        {
            if (Application.isPlaying) Destroy(existing.gameObject);
            else DestroyImmediate(existing.gameObject);
        }
    }

    private void CreateFloor(Transform parent, int layer)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.layer = layer;
        floor.transform.SetParent(parent, false);
        floor.transform.localPosition = new Vector3(0, -floorThickness * 0.5f, 0);
        floor.transform.localScale = new Vector3(arenaSize.x, floorThickness, arenaSize.y);
        if (defaultFloorMaterial != null) floor.GetComponent<Renderer>().sharedMaterial = defaultFloorMaterial;
    }

    private void CreateWalls(Transform parent, int layer)
    {
        GameObject wallGroup = new GameObject("Walls");
        wallGroup.transform.SetParent(parent, false);

        float halfX = arenaSize.x * 0.5f;
        float halfZ = arenaSize.y * 0.5f;
        float posY = wallHeight * 0.5f;

        CreateWall(wallGroup.transform, new Vector3(0, posY, halfZ), new Vector3(arenaSize.x, wallHeight, wallThickness), "Wall_North", layer);
        CreateWall(wallGroup.transform, new Vector3(0, posY, -halfZ), new Vector3(arenaSize.x, wallHeight, wallThickness), "Wall_South", layer);
        CreateWall(wallGroup.transform, new Vector3(halfX, posY, 0), new Vector3(wallThickness, wallHeight, arenaSize.y), "Wall_East", layer);
        CreateWall(wallGroup.transform, new Vector3(-halfX, posY, 0), new Vector3(wallThickness, wallHeight, arenaSize.y), "Wall_West", layer);
    }

    private void CreateWall(Transform parent, Vector3 pos, Vector3 size, string name, int layer)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.tag = "Obstacle";
        wall.layer = layer;
        wall.transform.SetParent(parent, false);
        wall.transform.localPosition = pos;
        wall.transform.localScale = size;
        if (defaultBlockMaterial != null) wall.GetComponent<Renderer>().sharedMaterial = defaultBlockMaterial;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0f, 1f, 1f, 0.7f); // 統一青色線框

        if (blocks != null)
        {
            foreach (var b in blocks)
            {
                Gizmos.DrawWireCube(b.localPosition, b.size);
            }
        }
    }
}