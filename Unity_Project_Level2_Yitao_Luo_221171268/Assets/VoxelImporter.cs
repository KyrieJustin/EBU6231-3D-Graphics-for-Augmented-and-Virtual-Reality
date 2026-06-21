using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Globalization;

public class VoxelImporter : MonoBehaviour
{
    [Header("Settings")]
    public Material voxelMaterial;

    string bodyFile = "body_data";
    string watchFile = "watch_data";
    string faceFile = "face_data";
    string nameFile = "name_data";

    void Start()
    {
        // 游戏开始时，强制重新生成一次，以修复“变白”的问题
        // 并且会自动保留你在编辑器里调好的位置
        GenerateModel();
    }

    [ContextMenu("Generate Model Now")]
    public void GenerateModel()
    {
        // --- 步骤1：备份位置信息 ---
        // 在删除之前，先看看你把它们摆在哪里了
        Vector3 bodyPos = Vector3.zero;
        Quaternion bodyRot = Quaternion.identity;
        Vector3 namePos = Vector3.zero;
        Quaternion nameRot = Quaternion.identity;

        Transform existingBody = transform.Find("SelfPortrait");
        if (existingBody != null)
        {
            bodyPos = existingBody.localPosition;
            bodyRot = existingBody.localRotation;
        }

        Transform existingName = transform.Find("NameLogo");
        if (existingName != null)
        {
            namePos = existingName.localPosition;
            nameRot = existingName.localRotation;
        }

        // --- 步骤2：清理旧模型 ---
        // 必须倒序删除，防止报错
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            // 只删除我们需要生成的，防止误删其他东西
            if (child.name == "SelfPortrait" || child.name == "NameLogo")
            {
                DestroyImmediate(child);
            }
        }

        Debug.Log("正在重新生成模型并恢复位置...");

        // --- 步骤3：重新生成 ---
        ImportVoxelFile(bodyFile, 1.0f, "SelfPortrait");
        ImportVoxelFile(watchFile, 0.2f, "SelfPortrait");
        ImportVoxelFile(faceFile, 0.25f, "SelfPortrait");

        ImportVoxelFile(nameFile, 0.25f, "NameLogo");

        // --- 步骤4：恢复位置 ---
        // 把新生成的物体移回你之前摆放的地方
        Transform newBody = transform.Find("SelfPortrait");
        if (newBody != null)
        {
            newBody.localPosition = bodyPos;
            newBody.localRotation = bodyRot;
        }

        Transform newName = transform.Find("NameLogo");
        if (newName != null)
        {
            newName.localPosition = namePos;
            newName.localRotation = nameRot;
        }

        Debug.Log("模型已修复颜色并归位！");
    }

    void ImportVoxelFile(string fileName, float scale, string parentName)
    {
        TextAsset textFile = Resources.Load<TextAsset>(fileName);
        if (textFile == null) return;

        Transform parent = transform.Find(parentName);
        if (parent == null)
        {
            GameObject p = new GameObject(parentName);
            p.transform.parent = this.transform;
            p.transform.localPosition = Vector3.zero; // 初始先归零，最后会恢复
            p.transform.localRotation = Quaternion.identity;
            p.transform.localScale = Vector3.one;
            parent = p.transform;
        }

        string[] lines = textFile.text.Split('\n');
        MaterialPropertyBlock propBlock = new MaterialPropertyBlock();

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(' ');
            if (parts.Length >= 6)
            {
                try
                {
                    float x = float.Parse(parts[0], CultureInfo.InvariantCulture);
                    float y = float.Parse(parts[1], CultureInfo.InvariantCulture);
                    float z = float.Parse(parts[2], CultureInfo.InvariantCulture);
                    float r = float.Parse(parts[3], CultureInfo.InvariantCulture);
                    float g = float.Parse(parts[4], CultureInfo.InvariantCulture);
                    float b = float.Parse(parts[5], CultureInfo.InvariantCulture);

                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.transform.parent = parent;
                    cube.transform.localPosition = new Vector3(x, y, z);
                    cube.transform.localScale = new Vector3(scale, scale, scale);

                    Renderer rend = cube.GetComponent<Renderer>();
                    if (voxelMaterial != null) rend.sharedMaterial = voxelMaterial;

                    // 使用 PropertyBlock 上色（解决变黄问题）
                    Color col = new Color(r, g, b);
                    propBlock.SetColor("_BaseColor", col);
                    propBlock.SetColor("_Color", col);
                    rend.SetPropertyBlock(propBlock);
                }
                catch { }
            }
        }
    }
}