using System.Collections.Generic;
using UnityEngine;

public enum GameMode
{
    CarRace = 0,
    BikeRace = 1,
    FreeDrive = 2,
    TimeChallenge = 3,
    CoinCollection = 4
}

[System.Serializable]
public class VehicleInfo
{
    public string id;
    public string displayName;
    public bool isBike;
    public int unlockCost;
    public float maxSpeed;
    public float acceleration;
    public float handling;
    public Color bodyColor;
    public Color accentColor;
    public float scale = 1f;
    public float wheelSize = 1f;
    public bool isMonster;
    public bool isPolice;
}

public static class VehicleCatalog
{
    public static List<VehicleInfo> GetAll()
    {
        return new List<VehicleInfo>
        {
            // CARS
            new VehicleInfo { id="RedCar", displayName="Red Sports Car", isBike=false, unlockCost=0, maxSpeed=32f, acceleration=18f, handling=1.0f, bodyColor=new Color(0.95f,0.15f,0.15f), accentColor=Color.white },
            new VehicleInfo { id="BlueCar", displayName="Blue Racing Car", isBike=false, unlockCost=100, maxSpeed=34f, acceleration=19f, handling=1.05f, bodyColor=new Color(0.15f,0.45f,0.95f), accentColor=Color.yellow },
            new VehicleInfo { id="YellowCar", displayName="Yellow Supercar", isBike=false, unlockCost=200, maxSpeed=37f, acceleration=21f, handling=1.1f, bodyColor=new Color(1.0f,0.82f,0.1f), accentColor=new Color(0.1f,0.1f,0.1f) },
            new VehicleInfo { id="GreenMonster", displayName="Green Monster Car", isBike=false, unlockCost=350, maxSpeed=30f, acceleration=17f, handling=0.9f, bodyColor=new Color(0.2f,0.78f,0.25f), accentColor=new Color(0.15f,0.15f,0.15f), scale=1.25f, wheelSize=1.55f, isMonster=true },
            new VehicleInfo { id="PoliceCar", displayName="Police Cartoon Car", isBike=false, unlockCost=300, maxSpeed=35f, acceleration=20f, handling=1.05f, bodyColor=new Color(0.92f,0.95f,1f), accentColor=new Color(0.15f,0.35f,0.85f), isPolice=true },

            // BIKES
            new VehicleInfo { id="RedBike", displayName="Red Sports Bike", isBike=true, unlockCost=0, maxSpeed=33f, acceleration=20f, handling=1.2f, bodyColor=new Color(0.95f,0.12f,0.12f), accentColor=Color.white, scale=0.9f, wheelSize=1.05f },
            new VehicleInfo { id="BlueBike", displayName="Blue Racing Bike", isBike=true, unlockCost=150, maxSpeed=35f, acceleration=21f, handling=1.25f, bodyColor=new Color(0.1f,0.5f,0.98f), accentColor=Color.white, scale=0.9f, wheelSize=1.05f },
            new VehicleInfo { id="YellowBike", displayName="Yellow Motorcycle", isBike=true, unlockCost=250, maxSpeed=36f, acceleration=22f, handling=1.2f, bodyColor=new Color(1.0f,0.8f,0.08f), accentColor=new Color(0.2f,0.2f,0.2f), scale=0.92f, wheelSize=1.1f },
            new VehicleInfo { id="DirtBike", displayName="Cartoon Dirt Bike", isBike=true, unlockCost=400, maxSpeed=34f, acceleration=20f, handling=1.15f, bodyColor=new Color(1.0f,0.45f,0.1f), accentColor=new Color(0.2f,0.2f,0.2f), scale=0.95f, wheelSize=1.25f }
        };
    }

    public static VehicleInfo Get(string id)
    {
        foreach (var v in GetAll())
            if (v.id == id) return v;
        return GetAll()[0];
    }

    public static List<VehicleInfo> GetCars()
    {
        return GetAll().FindAll(v => !v.isBike);
    }

    public static List<VehicleInfo> GetBikes()
    {
        return GetAll().FindAll(v => v.isBike);
    }
}
public static System.Collections.Generic.List<VehicleInfo> GetCars()
{
    return GetAll().FindAll(v => !v.isBike);
}

public static System.Collections.Generic.List<VehicleInfo> GetBikes()
{
    return GetAll().FindAll(v => v.isBike);
}
