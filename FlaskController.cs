using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlaskController : MonoBehaviour
{
    [SerializeField] private Transform valveHandle;
    [SerializeField] private float airMass = 0f;
    [SerializeField] private float emptyFlaskMass = 0.5f;

    private bool isValveOpen = false;
    private bool isConnectedToVacuum = false;

    public bool IsValveOpen => isValveOpen;
    public float TotalMass => emptyFlaskMass + airMass;

    public void SetValveOpen(bool open)
    {
        isValveOpen = open;
        
        // Анимация поворота крана на 90 градусов
        if (valveHandle != null)
        {
            float targetAngle = open ? 90f : 0f;
            valveHandle.localRotation = Quaternion.Euler(0f, targetAngle, 0f);
        }
        
        Debug.Log($"[Колба] Кран {(open ? "открыт" : "закрыт")}");
    }

    // Удобный метод для закрытия крана (использует SetValveOpen)
    public void CloseValve()
    {
        SetValveOpen(false);
    }

    public void ConnectToVacuumSystem()
    {
        isConnectedToVacuum = true;
        Debug.Log("[Колба] Подключена к вакуумной системе");
    }

    public void DisconnectFromVacuumSystem()
    {
        isConnectedToVacuum = false;
        Debug.Log("[Колба] Отсоединена от вакуумной системы");
    }

    public void UpdateAirMass(float mass)
    {
        airMass = Mathf.Max(0f, mass);
    }

    public void ResetFlask()
    {
        SetValveOpen(false);
        DisconnectFromVacuumSystem();
        UpdateAirMass(0.001f); // Начальная масса воздуха
        Debug.Log("[Колба] Сброшена в начальное состояние");
    }
}

