using System;
using UnityEngine;

//Controlls the water
public class WaterController : MonoBehaviour {

	public static WaterController current;

    [Header("Gerstner Waves Variables")]

    [SerializeField]
    private GerstnerData[] waveData;

    [SerializeField]
    private Material material;
	void Awake() 
    {
        if (current != null) Destroy(this);

		current = this;

        waveData = GetDataFromMaterial();
	}

    public GerstnerData[] GetDataFromMaterial()
    {
        if (material != null)
        {
            GerstnerData[] data = {
                new GerstnerData(material.GetFloat("_Wavelength1"), material.GetFloat("_Speed1"), material.GetFloat("_Steepness1"),  material.GetVector("_Direction1")),
                new GerstnerData(material.GetFloat("_Wavelength2"), material.GetFloat("_Speed2"), material.GetFloat("_Steepness2"),  material.GetVector("_Direction2")),
                new GerstnerData(material.GetFloat("_Wavelength3"), material.GetFloat("_Speed3"), material.GetFloat("_Steepness3"),  material.GetVector("_Direction3")),
                new GerstnerData(material.GetFloat("_Wavelength4"), material.GetFloat("_Speed4"), material.GetFloat("_Steepness4"),  material.GetVector("_Direction4")),
                new GerstnerData(material.GetFloat("_Wavelength5"), material.GetFloat("_Speed5"), material.GetFloat("_Steepness5"),  material.GetVector("_Direction5")),
                new GerstnerData(material.GetFloat("_Wavelength6"), material.GetFloat("_Speed6"), material.GetFloat("_Steepness6"),  material.GetVector("_Direction6")),
                new GerstnerData(material.GetFloat("_Wavelength7"), material.GetFloat("_Speed7"), material.GetFloat("_Steepness7"),  material.GetVector("_Direction7")),
                new GerstnerData(material.GetFloat("_Wavelength8"), material.GetFloat("_Speed8"), material.GetFloat("_Steepness8"),  material.GetVector("_Direction8")),
                new GerstnerData(material.GetFloat("_Wavelength9"), material.GetFloat("_Speed9"), material.GetFloat("_Steepness9"),  material.GetVector("_Direction9")),
                new GerstnerData(material.GetFloat("_Wavelength10"), material.GetFloat("_Speed10"), material.GetFloat("_Steepness10"),  material.GetVector("_Direction10")),
                new GerstnerData(material.GetFloat("_Wavelength11"), material.GetFloat("_Speed11"), material.GetFloat("_Steepness11"),  material.GetVector("_Direction11")),
                new GerstnerData(material.GetFloat("_Wavelength12"), material.GetFloat("_Speed12"), material.GetFloat("_Steepness12"),  material.GetVector("_Direction12")),
            };
            return data;
        }

        // Debug.LogError("GetDataFromMaterial(): Material is NULL!");
        return waveData;
    }

    public float getHeightAtPosition(Vector3 position) 
    {   
        float time = Time.timeSinceLevelLoad;
        Vector3 currentPosition = GetWaveAddition(position, time);

        for (int i = 0; i < 3; i++) {
            Vector3 diff = new Vector3(position.x - currentPosition.x, 0, position.z - currentPosition.z);
            currentPosition = GetWaveAddition(diff, time);
        }

        return currentPosition.y;
    }

    public Vector3 GetWaveAddition(Vector3 position, float timeSinceStart) 
    {
        Vector3 result = new Vector3();
        
        foreach (GerstnerData data in waveData) 
        {
            result += WaveTypes.GerstnerWave(position, data.Direction, data.Steepness, data.WaveLength, data.Speed, timeSinceStart);
        }

        return result;
    }
}

[System.Serializable]
public class GerstnerData {
    [Header("Gerstner Data")]
    public float WaveLength = 0.1f;
    public float Speed = 0.1f;
    [Range(0.0f, 1.0f)] public float Steepness = 0.5f;
    public Vector2 Direction = new Vector2(1, 0);

    public GerstnerData(float WaveLength, float Speed, float Steepness, Vector2 Direction) 
    {
        this.WaveLength = WaveLength;
        this.Speed = Speed;
        this.Steepness = Steepness;
        this.Direction = Direction;
    }
}