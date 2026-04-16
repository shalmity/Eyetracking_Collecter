using System.Collections.Generic;

public class Question_properties /*************** Survey question properties **************/
{
    //properties common for all items
    public int id;
    public string[] nameId;
    public int index;
    public string typ;
    public bool povinnost;
    public bool hasOtherOption;
    public bool includeYear;
    public string helpText;
    public string otazka;

    //for multiple choice questions
    public List<string> moznost = new List<string>();

    //for scale question
    public string lNazev;
    public string pNazev;
    public int dolniHranice;
    public int horniHranice;

    //for grid questions)
    public int pocetSloupcu;
    public int pocetRadku;
    public List<string> moznostSl = new List<string>();
    public List<string> moznostRd = new List<string>();
}
