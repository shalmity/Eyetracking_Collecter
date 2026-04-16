using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextureHeatmap : MonoBehaviour
{
    CoordManager coord;
    Manager manager;
    private float time_Repeat;
    private float timeDelay_Repeat;

    // About Shader Interaction

    int num = 500;
    public Material mMaterial;
    MeshRenderer mMeshRenderer;

    List<float[]> mPointsList = new List<float[]>();
    int currentArrayIndex = 0;
    float[] mPoints;
    int mHitCount;

    private GameObject quad;
    private Texture textures;
    private Renderer quadRenderer;
    private Texture MainTextures;
    public GameObject lineRenderer;

    public GameObject numObj;
    public GameObject numObj2;
    private Vector3 befVector;
    private Vector3 nowVector;
    int i = 0;
    int counter = 0;

    // Shader Interaction Variable End

    public float Texture_X, Texture_Y;
    float[] arrayForShader;
    void Awake()
    {
        coord = GameObject.Find("CoordManager").GetComponent<CoordManager>();
        manager = GameObject.Find("Manager").GetComponent<Manager>();
    }

    void Start()
    {
        mMeshRenderer = GetComponent<MeshRenderer>();
        mMaterial = mMeshRenderer.material;
        mPoints = new float[num];
        mPointsList.Add(new float[1023]);
        MainTextures = mMaterial.mainTexture;
        time_Repeat = 0f;
        timeDelay_Repeat = 0.02f;
    }

    public void Update()
    {
        
        time_Repeat += Time.deltaTime;
        
        if (coord.IsLoadAbled == false)
        {
            if (time_Repeat >= timeDelay_Repeat)
            {
                Texture_X = (coord.Coord_X * 4 - 2);
                Texture_Y = -(coord.Coord_Y * 4 - 2);

                //CoordManager의 좌표값을 텍스쳐에 맞춰 전환한 값 출력
                //Debug.Log("Texture Coord : Ray_X : " + Texture_X + ", Ray_Y : " + Texture_Y);

                if (coord.IsTransfferAbled == true)
                {
                    addHitPoint(Texture_X, Texture_Y);
                }
                SwitchDistance();
                SwitchScale();
                time_Repeat = 0f;
            }
        }
        else
        {
            if (time_Repeat >= timeDelay_Repeat)
            {
                if (i < coord.coord_x.Count)
                {
                    print(coord.coord_x.Count);
                    if(manager.mode == "Heatmap")
                    {
                        Texture_X = (coord.coord_x[i] * 4 - 2);
                        Texture_Y = -(coord.coord_y[i] * 4 - 2);

                        addHitPoint(Texture_X, Texture_Y);
                        SwitchDistance();
                        SwitchScale();
                        time_Repeat = 0f;
                        i++;
                    }
                    else if(manager.mode == "Numbers")
                    {
                        GameObject newObject = Instantiate(numObj2, new Vector3(coord.coord_x[i] - 0.5f, -(coord.coord_y[i] - 0.5f), 1.99f), Quaternion.identity);
                        newObject.GetComponent<TMP_Text>().text = (i + 1).ToString();
                        
                        nowVector = newObject.transform.position;
                        time_Repeat = 0f;
                        if (befVector != Vector3.zero)
                        {
                            GameObject line = Instantiate(lineRenderer, new Vector3(coord.coord_x[i] - 0.5f, -(coord.coord_y[i] - 0.5f), 1.99f), Quaternion.identity);
                            line.GetComponent<LineRenderer>().startColor = Color.red;
                            line.GetComponent<LineRenderer>().endColor = Color.red;
                            line.GetComponent<LineRenderer>().startWidth = 0.01f;
                            line.GetComponent<LineRenderer>().endWidth = 0.01f;
                            line.GetComponent<LineRenderer>().positionCount = 2;
                            line.GetComponent<LineRenderer>().SetPosition(0, befVector);
                            line.GetComponent<LineRenderer>().SetPosition(1, nowVector);
                        }
                        befVector = nowVector;
                        i++;
                    }
                    else
                    {
                        GameObject newObject = Instantiate(numObj, new Vector3(coord.coord_x[i] - 0.5f, -(coord.coord_y[i] - 0.5f), 1.99f), Quaternion.identity);
                        newObject.GetComponent<TMP_Text>().text = (i + 1).ToString();
                        Texture_X = (coord.coord_x[i] * 4 - 2);
                        Texture_Y = -(coord.coord_y[i] * 4 - 2);

                        addHitPoint(Texture_X, Texture_Y);
                        SwitchDistance();
                        SwitchScale();
                        time_Repeat = 0f;
                        i++;
                    }
                }
                else
                {
                    coord.IsLoadAbled = false;
                    i = 0;
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.L))
        {
            if(manager.isSaveScene)
            {
                GetComponent<MeshRenderer>().material = manager.savedMaterials[counter];
                mMaterial = GetComponent<MeshRenderer>().material;
                counter++;
                if (counter > 10)
                    counter = 0;
            }
            if(manager.isLoadScene)
            {
                GetComponent<MeshRenderer>().material = manager.loadedMaterials[counter];
                mMaterial = GetComponent<MeshRenderer>().material;
                counter++;
                if (counter > 10)
                    counter = 0;
            }
        }
    }

    public void addHitPoint(float x, float y)
    {
        /*if (MainTextures != coord.quadRenderer.material.mainTexture)
         {
             mHitCount = 0;
             MainTextures = coord.quadRenderer.material.mainTexture;
         }

         mPoints[mHitCount * 3] = x;
         mPoints[mHitCount * 3 + 1] = y;
         mPoints[mHitCount * 3 + 2] = Random.Range(1f, 1.5f);

         mHitCount++;
         mHitCount %= num;

         mMaterial.SetFloatArray("_Hits", mPoints);
         mMaterial.SetInt("_HitCount", mHitCount);*/

        /*if (MainTextures != coord.quadRenderer.material.mainTexture)
        {
            mHitCount = 0;
            MainTextures = coord.quadRenderer.material.mainTexture;
            mPoints.Clear();
        }

        mHitCount %= num;

        mPoints.Add(x);
        mPoints.Add(y);
        mPoints.Add(Random.Range(1f, 1.5f));

        mHitCount++;

        arrayForShader = mPoints.ToArray();
        mMaterial.SetFloatArray("_Hits", arrayForShader);
        mMaterial.SetInt("_HitCount", mHitCount);*/
        mHitCount++;
        int new_mHitCount = mHitCount % 341;

        if (new_mHitCount % 341 == 0) {
            print("실행됨");
            mPointsList.Add(new float[1023]);
            currentArrayIndex++;
        }

        mPointsList[currentArrayIndex][new_mHitCount * 3] = x;
        mPointsList[currentArrayIndex][new_mHitCount * 3 + 1] = y;
        mPointsList[currentArrayIndex][new_mHitCount * 3 + 2] = Random.Range(1f, 1.5f);
        
        if(currentArrayIndex == 0)
        {
            print("실행중");
            mMaterial.SetFloatArray("_Hits", mPointsList[currentArrayIndex]);
        }
        else if(currentArrayIndex == 1)
        {
            print("실행중2");
            mMaterial.SetFloatArray("_Hittwo", mPointsList[currentArrayIndex]);
        }
        else if (currentArrayIndex == 2)
        {
            print("실행중3");
            mMaterial.SetFloatArray("_Hitthree", mPointsList[currentArrayIndex]);
        }
        mMaterial.SetInt("_HitCount", mHitCount);
    }
    private void SwitchDistance()
    {
        //Debug.Log("Current distance is " + coord.distance);
        if(coord.distance == CoordManager.Distance.close)
        {
            //Debug.Log("Close Activated");
            transform.position = new Vector3(0,0,2);
        }
        if(coord.distance == CoordManager.Distance.far)
        {
            //Debug.Log("Far Activated");
            transform.position = new Vector3(0,0,4);
        }
    }

    private void SwitchScale()
    {
        //Debug.Log("Current Scale is " + coord.xyscale + "*" + coord.xyscale);
        if (coord.xyscale == CoordManager.XYScale.small)
        {
            //Debug.Log("1X1 Activated");
            transform.localScale = new Vector3(1, 1, 1);
        }
        if (coord.xyscale == CoordManager.XYScale.middle)
        {
            Debug.Log("2X2 Activated");
            transform.localScale = new Vector3(2, 2, 1);
        }
    }
}
