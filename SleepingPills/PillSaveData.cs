using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using MSCLoader;
using UnityEngine;

public class PillSaveData
{
    public List<Vector3> Pos;

    public List<Quaternion> Rot;

    public List<int> PillCount;

    public float Overdose;

    public static string SavePath;

    public PillSaveData()
    {
        Pos = new List<Vector3>();
        Rot = new List<Quaternion>();
        PillCount = new List<int>();
        Overdose = 0f;
    }

    public PillSaveData(List<Vector3> pos, List<Quaternion> rot, List<int> pillCount, float overdose)
    {
        Pos = pos;
        Rot = rot;
        PillCount = pillCount;
        Overdose = overdose;
    }

    public static void Serialize<T>(T data, string path)
    {
        try
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            XmlWriter xmlWriter = XmlWriter.Create(new StreamWriter(path));
            xmlSerializer.Serialize(xmlWriter, data);
            xmlWriter.Close();
        }
        catch (Exception ex)
        {
            ModConsole.Error(ex.ToString());
        }
    }

    public static T Deserialize<T>(string path) where T : new()
    {
        try
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            XmlReader xmlReader = XmlReader.Create(new StreamReader(path));
            return (T)xmlSerializer.Deserialize(xmlReader);
        }
        catch
        {
        }
        return new T();
    }
}
