using UnityEngine;
using UnityEngine.UI;

public class Question_HandlePin : MonoBehaviour /*************** Handle the pin color, orientation and index (based on question answered state) **************/
{
    public GameObject store;
    public Image img;
    public Color answeredColor;
    public Color UnAnsweredColor;
    StoreAnswer answer;
    GameObject player;

    void Start()
    {
        answer = store.GetComponentInChildren<StoreAnswer>();
        player = GameObject.FindGameObjectWithTag("Player");
        Text text = gameObject.GetComponentInChildren<Text>();
        text.text = (answer.questionIndex + 1).ToString();
    }

    void Update()
    {
        var lookPos = player.transform.position - transform.position;
        lookPos.y = 0;
        var rotation = Quaternion.LookRotation(lookPos);
        transform.rotation = rotation;
        if (answer.answered)
        {
            img.color = answeredColor;
        }
        else
        {
            img.color = UnAnsweredColor;
        }
    }
}
