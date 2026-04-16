using UnityEngine;

public class ShuffleMultipleAnswers : MonoBehaviour /*************** Shuffle the multiple answers **************/
{
    public bool shuffleChildItems = false;
    void Start()
    {
        if (shuffleChildItems)
        {
            int childCount = gameObject.transform.childCount;
            for (int i = 0; i < childCount; i++)
            {
                gameObject.transform.GetChild(i).SetSiblingIndex(Random.Range(0, childCount - 1));
            }
        }
    }
}
