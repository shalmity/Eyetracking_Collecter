using System.Collections.Generic;
using UnityEngine;

public class LoadHeatmap : MonoBehaviour
{
    public string[] csvFileNames;  // 'Resources' 폴더 내의 CSV 파일 이름 (확장자 제외)
    public Texture2D[] texture;
    private Color[] colorMap;
    int i = 0;
    private float textureHeight = 512;
    private float textureWidth = 512;
    public float gamma = 0.5f;

    void Start()
    {
        /*InitializeColorMap();
        Dictionary<Vector2, int> dataMap = LoadDataFromCSV(csvFileNames[i]);
        texture = GenerateTexture(dataMap);
        GetComponent<Renderer>().material.mainTexture = texture;*/
    }

    Dictionary<Vector2, int> LoadDataFromCSV(string fileName)
    {
        TextAsset data = Resources.Load<TextAsset>(fileName);
        string[] lines = data.text.Split('\n');
        Dictionary<Vector2, int> dataMap = new Dictionary<Vector2, int>();

        for (int y = 0; y < lines.Length; y++)
        {
            string[] values = lines[y].Split(',');
            for (int x = 0; x < values.Length; x++)
            {
                if (!string.IsNullOrEmpty(values[x]))
                {
                    int value = Mathf.Clamp(int.Parse(values[x]), 0, 255);
                    dataMap[new Vector2(x, y)] = value;
                }
            }
        }
        return dataMap;
    }

    Texture2D GenerateTexture(Dictionary<Vector2, int> dataMap)
    {
        int width = int.MinValue;
        int height = int.MinValue;

        foreach (KeyValuePair<Vector2, int> entry in dataMap)
        {
            width = Mathf.Max(width, (int)entry.Key.x + 1);
            height = Mathf.Max(height, (int)entry.Key.y + 1);
        }
        
        Texture2D originalTex = texture[i];

        // Create a new texture with the same width and height as the original
        Texture2D tex = new Texture2D(originalTex.width, originalTex.height);

        tex.SetPixels(originalTex.GetPixels());
        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                Vector2 key = new Vector2(x, y);
                if (dataMap.TryGetValue(key, out int intValue))
                {
                    if (intValue == 0)
                    {
                        
                    }
                    else
                    {
                        // int 값을[0, 1] 범위로 정규화
                        float normalizedValue = intValue / 255.0f;
                        // 감마 보정 적용
                        float correctedValue = GammaCorrection(normalizedValue);
                        tex.SetPixel(y, -x, InitializeColorMap(correctedValue));
                    }
                }
            }
        }
        tex.Apply();
        return tex;
    }

    float GammaCorrection(float value)
    {
        // 감마 보정 적용
        return Mathf.Pow(value, gamma);
    }

    Color InitializeColorMap(float value)
    {
        if (value < 0.33f)
        {
            return Color.Lerp(Color.green, Color.yellow, value / 0.33f);
        }
        else if (value < 0.66f)
        {
            return Color.Lerp(Color.yellow, new Color(1.0f, 0.5f, 0f), (value - 0.33f) / 0.33f);
        }
        else
        {
            return Color.Lerp(new Color(1.0f, 0.5f, 0f), Color.red, (value - 0.66f) / 0.34f);
        }
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Dictionary<Vector2, int> dataMap = LoadDataFromCSV(csvFileNames[i]);
            texture[i] = GenerateTexture(dataMap);
            GetComponent<Renderer>().material.mainTexture = texture[i];

            i++;
            if (i == csvFileNames.Length) i = 0;
        }
    }
}