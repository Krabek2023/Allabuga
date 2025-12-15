using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThermometerController : MonoBehaviour
{
    [SerializeField] private float baseTemperature = 293.15f; // 20°C в Кельвинах
    [SerializeField] private float temperatureVariation = 2f;

    public float GetTemperature()
    {
        // Добавляем небольшие случайные колебания температуры
        float variation = UnityEngine.Random.Range(-temperatureVariation, temperatureVariation);
        return baseTemperature + variation;
    }
}
