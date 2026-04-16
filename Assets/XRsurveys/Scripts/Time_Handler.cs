using UnityEngine;
using UnityEngine.UI;

public class Time_Handler : MonoBehaviour /*************** Handles the Time - type questions ***************/
{
    public int hour;
    public int minute;
    public int second;
    public InputField hoursInput;
    public InputField minutesInput;
    public InputField secondsInput;
    public int Add(int max, int time)
    {
        if (time == max)
        {
            time = 0;
        }
        else
        {
            time++;
        }
        return time;
    }
    public int Subtract(int max, int time)
    {
        if (time == 0)
        {
            time = max;
        }
        else
        {
            time--;
        }
        return time;
    }
    public void AddHour()
    {
        hour = Add(23, hour);
        SendTime();
    }
    public void SubtractHour()
    {
        hour = Subtract(23, hour);
        SendTime();
    }
    public void AddDurHour()
    {
        hour = Add(72, hour);
        SendTime();
    }
    public void SubtractDurHour()
    {
        hour = Subtract(72, hour);
        SendTime();
    }
    public void AddMinute()
    {
        minute = Add(59, minute);
        SendTime();
    }
    public void SubtractMinute()
    {
        minute = Subtract(59, minute);
        SendTime();
    }
    public void AddSecond()
    {
        second = Add(59, second);
        SendTime();
    }
    public void SubtractSecond()
    {
        second = Subtract(59, second);
        SendTime();
    }
    public void SendTime()
    {
        string sHour = hour.ToString("d2");
        hoursInput.text = sHour;
        string sMinute = minute.ToString("d2");
        minutesInput.text = sMinute;
        string sSecond = "00";
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        if (script.questionType == "DURATION")
        {
            checkTime();
            sSecond = second.ToString("d2");
            secondsInput.text = sSecond;
        }
        if (script.questionType == "DATETIME")
        {
            Date_Handler dateScript = GetComponent<Date_Handler>();
            dateScript.CheckDate();
        }
        else
        {
            script.saveAnswer(sHour + ":" + sMinute + ":" + sSecond);
        }
    }
    public void InsertHour()
    {
        int fixedNumber = prevodNaInt(hoursInput.text);
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        if (script.questionType == "DURATION")
        {
            hour = omezeni(fixedNumber, 72, 0);
        }
        else
        {
            hour = omezeni(fixedNumber, 23, 0);
        }
        hoursInput.text = hour.ToString();
        SendTime();
        PlayerMove_Movement.canMove = true;
    }
    public void InsertMinute()
    {
        int fixedNumber = prevodNaInt(minutesInput.text);
        minute = omezeni(fixedNumber, 59, 0);
        minutesInput.text = minute.ToString();
        SendTime();
        PlayerMove_Movement.canMove = true;
    }
    public void InsertSecond()
    {
        int fixedNumber = prevodNaInt(secondsInput.text);
        second = omezeni(fixedNumber, 59, 0);
        secondsInput.text = second.ToString();
        SendTime();
        PlayerMove_Movement.canMove = true;
    }
    public int omezeni(int number, int max, int min)
    {
        number = Mathf.Clamp(number, min, max);
        return number;
    }
    public void checkTime()
    {
        if (hoursInput.text == "")
        {
            hoursInput.text = hour.ToString("d2");
        }
        if (minutesInput.text == "")
        {
            minutesInput.text = minute.ToString("d2");
        }
    }
    public void defaultValues()
    {
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        hour = 0;
        minute = 0;
        second = 0;
        hoursInput.text = "";
        minutesInput.text = "";
        if (script.questionType == "DURATION")
        {
            secondsInput.text = "";
        }
        string toSave = "";
        script.saveAnswer(toSave);
    }
    public int prevodNaInt(string prevod) //convert string to int
    {
        int prevodInt;
        bool uspesnyPrevod = int.TryParse(prevod, out prevodInt);
        if (uspesnyPrevod)
        {
            return (prevodInt);
        }
        else
        {
            //Debug.Log("<Color=red> Neúspěšný převod řetězce na číslo </color>");
            return (0);
        }
    }
}
