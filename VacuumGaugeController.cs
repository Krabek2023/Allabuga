using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VacuumGaugeController : MonoBehaviour
{
    [SerializeField] private Transform needle;
    [SerializeField] private float minAngle = 0f;
    [SerializeField] private float maxAngle = 270f;
    [SerializeField] private float maxPressure = 101325f;

    private float currentPressure = 101325f;

    public void SetPressure(float pressure)
    {
        currentPressure = Mathf.Clamp(pressure, 0f, maxPressure);
        UpdateNeedlePosition();
    }

    private void UpdateNeedlePosition()
    {
        if (needle == null) return;
        
        float normalizedPressure = currentPressure / maxPressure;
        float angle = Mathf.Lerp(maxAngle, minAngle, normalizedPressure);
        needle.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void ResetGauge()
    {
        SetPressure(maxPressure);
        Debug.Log("[Вакуумметр] Сброшен");
    }
}