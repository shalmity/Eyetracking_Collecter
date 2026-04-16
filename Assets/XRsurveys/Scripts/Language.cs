using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class Language : MonoBehaviour /*************** Manages the language settings ***************/
{
    public GameObject menu;
    Dictionary<string, string> englishToCzech;
    Dictionary<string, string> CzechToEnglish;
    public Toggle engLangToggle;
    public static Language lang;
    public string actualLang = "en";

    void Start()
    {
        lang = this;
        setLang("en");
        FillDict();
    }

    public void setLang(string lang) //set language settings
    {
        PlayerPrefs.SetString("Language", lang);
        actualLang = PlayerPrefs.GetString("Language");
        Debug.Log("Language set to: " + actualLang);
    }

    public void FillDict() //use following translations
    {
        englishToCzech = new Dictionary<string, string>()
        {
            {"English", "English"},
            {"Česky", "Česky"},
            {"Language:", "Jazyk:"},
            {"Introduction", "Úvod"},
            {"Questions", "Otázky"},
            {"Tutorial", "Nápověda"},
            {"Settings", "Nastavení"},
            {"Go to survey", "Jít na průzkum"},
            {"Submit answers", "Odeslat odpovědi"},
            {"Are you sure you want to submit responses?", "Opravdu chcete odeslat odpovědi?"},
            {"After submission, you will not be able to change your answers.", "Po odeslání už nebude možné měnit Vaše odpovědi"},
            {"Submit", "Odeslat"},
            {"Submit answers and exit", "Odeslat odpovědi a ukončit průzkum"},            
            {"Cancel", "Zrušit"},
            {"Thank You!", "Děkujeme!"},
            {"Your submission has been processed.", "Odpovědi byly odeslány"},
            {"Ok", "Ok"},
            {"Unfilled mandatory questions", "Nevyplněné povinné otázky"},
            {"One or more mandatory questions have not been answered. You cannot proceed until these have been completed.", "Jedna nebo více povinných otázek nebylo zodpovězeno. Nemůžete pokračovat, dokud na tyto otázky neodpovíte."},
            {"Back", "Zpět"},
            {"Are you sure you want to exit?", "Opravdu chcete odejít?"},
            {"Unsubmitted survey will be lost.", "Neodeslaný průzkum bude ztracen"},
            {"Answers were successfully submitted", "Odpovědi byly úspěšně odeslány"},
            {"All questions", "Všechny otázky"},
            {"Incomplete questions", "Pouze nedokončené otázky"},
            {"Page: ", "Stránka: "},
            {"Exit survey", "Ukončit průzkum"}
        };
        CzechToEnglish = englishToCzech.ToDictionary(x => x.Value, x => x.Key);
    }

    public void SetLanguage()
    {
        if (engLangToggle.isOn)
        {
            setLang("en");
        }
        else
        {
            setLang("cz");
        }
        ChangeLanguage();
    }

    public void ChangeLanguage() //translate all text in menu
    {
        Text[] menuText = menu.GetComponentsInChildren<Text>(true);
        if (actualLang == "cz")
        {
            foreach (var text in menuText)
            {
                text.text = Translate(englishToCzech, text.text);
            }
        }
        else
        {
            foreach (var text in menuText)
            {
                text.text = Translate(CzechToEnglish, text.text);
            }
        }
    }

    public string Translate(Dictionary<string, string> lang, string toTranslate) //if translation exists, translate
    {
        if (lang.ContainsKey(toTranslate))
        {
            return lang[toTranslate];
        }
        else
        {
            return toTranslate;
        }
    }
}
