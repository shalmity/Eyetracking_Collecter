using UnityEngine;
using System.Collections.Generic;
using System.IO;

public static class CSVManager /*************** Management and creation of the .csv file for survey responses ***************/
{
    private static string responseDirectoryName = "SurveyResponses";
    private static string responseFileName = "XRS_Responses.csv";    
    private static string responseSeparator = "\t";    
    private static string timeStampHeader = "Timestamp";    
    
    public static void AppendToResponse(List<string> stringData, List<string> header, List<string> idHeader) //add the data to the .csv file
    {
        VerifyDirectory();
        VerifyFile(responseFileName, header, idHeader);
        using (StreamWriter sw = File.AppendText(GetFilePath(responseFileName)))
        {           
            string finalString = GetTimeStamp();            
            for (int i = 0; i < stringData.Count; i++)
            {                
                finalString += responseSeparator + stringData[i];
            }
            sw.WriteLine(finalString);
        }
    }
    public static void CreateResponse(string fileName, List<string> header, List<string> idHeader) //create the .csv file
    {
        VerifyDirectory();
        using (StreamWriter sw = File.CreateText(GetFilePath(fileName)))
        {
            string FinalString = timeStampHeader;
            string IdString = timeStampHeader;            
            for (int i = 0; i < header.Count; i++)
            {
                FinalString += responseSeparator + header[i];
                IdString += responseSeparator + idHeader[i];
            }
            sw.WriteLine(FinalString);
            sw.WriteLine(IdString);
        }
    }
    
    static void VerifyDirectory() //if directory doesn´t exist, create one
    {
        string dir = GetDirectoryPath();
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }

    static void VerifyFile(string fileName, List<string> header, List<string> idHeader) //if the file doesn´t exist, create one
    {
        string file = GetFilePath(fileName);
        if (!File.Exists(file))
        {
            CreateResponse(fileName, header, idHeader);
        }
    }
    
    static string GetDirectoryPath()
    {
        return Application.dataPath + "/" + responseDirectoryName;
    }

    static string GetFilePath(string name)
    {
        return GetDirectoryPath() + "/" + name;
    }

    static string GetTimeStamp()
    {
        return System.DateTime.UtcNow.ToString();
    }
    
}
