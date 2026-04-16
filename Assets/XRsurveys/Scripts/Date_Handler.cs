using UnityEngine;
using UnityEngine.UI;

public class Date_Handler : MonoBehaviour /*************** Handles the Date - type questions ***************/
{
    public InputField dayInput;
    public InputField monthInput;
    public GameObject yearIn;
    public int dayNum;
    public int monthNum;
    public int yearNum;
    public string toSave;
    public bool includeYear;
    InputField yearInput;

    private void Awake()
    {
        yearInput = yearIn.GetComponent<InputField>();
        if (!includeYear)
        {
            yearIn.SetActive(false);
        }
    }

    public void AddDay()
    {
        int fixedNumber = ConvertToInt(dayInput.text);
        fixedNumber++;
        dayNum = Limit(fixedNumber, 31, 1);
        CheckDate();
    }

    public void SubDay()
    {
        int fixedNumber = ConvertToInt(dayInput.text);
        fixedNumber--;
        dayNum = Limit(fixedNumber, 31, 1);
        CheckDate();
    }

    public void AddMonth()
    {
        int fixedNumber = ConvertToInt(monthInput.text);
        fixedNumber++;
        monthNum = Limit(fixedNumber, 12, 1);
        monthInput.text = monthNum.ToString("d2");
        CheckDate();
    }
    public void SubMonth()
    {
        int fixedNumber = ConvertToInt(monthInput.text);
        fixedNumber--;
        monthNum = Limit(fixedNumber, 12, 1);
        monthInput.text = monthNum.ToString("d2");
        CheckDate();
    }
    public void AddYear()
    {
        int fixedNumber = ConvertToInt(yearInput.text);
        fixedNumber++;
        yearNum = Limit(fixedNumber, 2100, 1);
        yearInput.text = yearNum.ToString("d2");
        CheckDate();
    }
    public void SubYear()
    {
        int fixedNumber = ConvertToInt(yearInput.text);
        fixedNumber--;
        yearNum = Limit(fixedNumber, 2100, 1);
        yearInput.text = yearNum.ToString("d2");
        CheckDate();
    }
    public int Limit(int number, int max, int min) //limit the numbers to min and max
    {
        number = Mathf.Clamp(number, min, max);
        return number;
    }
    public void Day()
    {
        int fixedNumber = ConvertToInt(dayInput.text);
        dayNum = Limit(fixedNumber, 31, 1);
        CheckDate();
    }
    public void Month()
    {
        int fixedNumber = ConvertToInt(monthInput.text);
        monthNum = Limit(fixedNumber, 12, 1);
        monthInput.text = monthNum.ToString("d2");
        CheckDate();
    }
    public void Year()
    {
        int fixedNumber = ConvertToInt(yearInput.text);
        yearNum = Limit(fixedNumber, 2100, 1);
        yearInput.text = yearNum.ToString("d2");
        CheckDate();
    }
    public void CheckDate() //solve the different day-count in each month
    {
        if ((dayNum > 28) && (monthNum == 2))
        {
            if ((yearNum % 4 == 0) || ((yearNum % 100 == 0) && (yearNum % 400 == 0)))
            {
                dayNum = 29;
            }
            else
            {
                dayNum = 28;
            }
        }
        if (dayNum > 30)
        {
            switch (monthNum)
            {
                case 1:
                    dayNum = 31;
                    break;
                case 3:
                    dayNum = 31;
                    break;
                case 4:
                    dayNum = 30;
                    break;
                case 5:
                    dayNum = 31;
                    break;
                case 6:
                    dayNum = 30;
                    break;
                case 7:
                    dayNum = 31;
                    break;
                case 8:
                    dayNum = 31;
                    break;
                case 9:
                    dayNum = 30;
                    break;
                case 10:
                    dayNum = 31;
                    break;
                case 11:
                    dayNum = 30;
                    break;
                case 12:
                    dayNum = 31;
                    break;
            }
        }
        dayInput.text = dayNum.ToString("d2");
        if (monthInput.text == "")
        {
            monthInput.text = monthNum.ToString("d2");
        }
        if (yearInput.text == "")
        {
            yearInput.text = yearNum.ToString("d2");
        }
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        toSave = yearInput.text + "-" + monthInput.text + "-" + dayInput.text;
        if (script.questionType == "DATETIME")  //if the question also require the time component
        {
            Time_Handler timeScript = GetComponent<Time_Handler>();
            timeScript.checkTime();
            string dateTimeSave = toSave + "T" + timeScript.hoursInput.text + ":" + timeScript.minutesInput.text + ":00";
            script.saveAnswer(dateTimeSave);
        }
        else
        {
            script.saveAnswer(toSave);
        }
        PlayerMove_Movement.canMove = true; //enable movement (PC player)
    }

    public void SetDefaultValues()
    {
        dayNum = 1;
        monthNum = 1;
        yearNum = 2020;
        dayInput.text = "";
        monthInput.text = "";
        yearInput.text = "";
        StoreAnswer script = GetComponentInParent<StoreAnswer>();
        toSave = "";
        script.saveAnswer(toSave);
    }
    public int ConvertToInt(string prevod) //convert string to int
    {
        int prevodInt;
        bool uspesnyPrevod = int.TryParse(prevod, out prevodInt);
        if (uspesnyPrevod)
        {
            return (prevodInt);
        }
        else
        {
            return (0);
        }
    }

}
