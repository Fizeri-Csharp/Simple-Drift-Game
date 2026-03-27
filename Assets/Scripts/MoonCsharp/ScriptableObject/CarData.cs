using MoonChsarp.Main;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
[CreateAssetMenu(fileName ="CarData",menuName = "MoonCsharp/Create Car Datas")]
public class CarData : ScriptableObject
{
    [Range(100,900)]
    public int id;

    public string Mark;
    public string Model;

    public Sprite Preview_Image;

    [Header("Количество Очков дрифта для открытия машины")]
    public int TargetDriftScore;

    [Header("Default Config")]
    public Config Config;
    

    public bool ISopen()
    {
        if(CurrencyController.GetMaxScore() < TargetDriftScore)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}

[System.Serializable]
public class Config
{
    [Header("WheelColiders settings")]
    public WheelColiderSettings FL;
    public WheelColiderSettings FR;
    public WheelColiderSettings RL;
    public WheelColiderSettings RR;
    [Header("Engine Settings")]
    public EngineSettings engineSettings;
}

[System.Serializable]
public class WheelColiderSettings
{
    [Header("Collider Center Position")]
    public float center_x = 0;
    public float center_y = -0.08f;
    public float center_z = 0;

    [Header("Friction")]
    public float ForwardFriction = 0.4f;
    public float SidewaysFriction = 0.3f;


}

[System.Serializable]
public class EngineSettings
{
    [Header("Basic Engine Setings")]
    public float MaxEngineTorque = 800;
    public float MaxRPM = 7000;
    public float MinRPM = 700;
    public DriveType DriveType;

    [Header("Gears")]
    public List<float> GearsRatio = new List<float>();
    public float minRatio;
    public float ReversGearRatio;

}


