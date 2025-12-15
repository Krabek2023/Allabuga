using UnityEngine;
using System;

/// <summary>
/// Управление лабораторной работой по определению молярной массы воздуха
/// Все взаимодействия логируются через Unity Console
/// </summary>
public class AirMolarMassExperiment : MonoBehaviour
{
    [Header("Основные компоненты")]
    [SerializeField] private FlaskController flask;
    [SerializeField] private VacuumPumpController vacuumPump;
    [SerializeField] private VacuumGaugeController vacuumGauge;
    [SerializeField] private ScaleController scale;
    [SerializeField] private ThermometerController thermometer;

    [Header("Константы эксперимента")]
    [SerializeField] private float gasConstant = 8.314462618f; // R в Дж/(моль·К)
    [SerializeField] private float knownVolume = 0.001f; // Объем колбы в м³ (1 литр)

    [Header("Расчетные параметры")]
    [SerializeField] private float initialMass; // m₁
    [SerializeField] private float vacuumMass; // m₂
    [SerializeField] private float initialPressure; // P₁ (атмосферное)
    [SerializeField] private float vacuumPressure; // P₂
    [SerializeField] private float currentTemperature; // T

    private ExperimentState currentState = ExperimentState.NotStarted;

    private enum ExperimentState
    {
        NotStarted,
        WeighingInitial,
        Evacuating,
        WeighingVacuum,
        Calculating,
        Completed
    }

    private void Start()
    {
        InitializeComponents();
        initialPressure = GetAtmosphericPressure();
        LogExperimentStatus("Эксперимент инициализирован. Атмосферное давление: " + initialPressure + " Па");
    }

    private void InitializeComponents()
    {
        if (flask == null) flask = FindObjectOfType<FlaskController>();
        if (vacuumPump == null) vacuumPump = FindObjectOfType<VacuumPumpController>();
        if (vacuumGauge == null) vacuumGauge = FindObjectOfType<VacuumGaugeController>();
        if (scale == null) scale = FindObjectOfType<ScaleController>();
        if (thermometer == null) thermometer = FindObjectOfType<ThermometerController>();

        ValidateComponents();
    }

    private void ValidateComponents()
    {
        if (flask == null) Debug.LogError("FlaskController не найден на сцене");
        if (vacuumPump == null) Debug.LogError("VacuumPumpController не найден");
        if (vacuumGauge == null) Debug.LogError("VacuumGaugeController не найден");
        if (scale == null) Debug.LogError("ScaleController не найден");
        if (thermometer == null) Debug.LogError("ThermometerController не найден");
    }

    /// <summary>
    /// Вызывается при размещении колбы на весах
    /// </summary>
    public void OnFlaskPlacedOnScale()
    {
        if (!scale.IsFlaskOnScale || flask == null) return;

        float measuredMass = scale.GetCurrentMass();
        
        switch (currentState)
        {
            case ExperimentState.NotStarted:
                initialMass = measuredMass;
                currentState = ExperimentState.WeighingInitial;
                LogExperimentStatus($"Взвешена колба с воздухом: m₁ = {initialMass:F6} кг");
                break;

            case ExperimentState.Evacuating:
                vacuumMass = measuredMass;
                currentState = ExperimentState.WeighingVacuum;
                LogExperimentStatus($"Взвешена колба после откачки: m₂ = {vacuumMass:F6} кг");
                break;
        }
    }

    /// <summary>
    /// Вызывается при подключении колбы к вакуумной системе
    /// </summary>
    public void OnFlaskConnectedToVacuumSystem()
    {
        if (currentState != ExperimentState.WeighingInitial)
        {
            LogExperimentStatus("Предупреждение: подключение к вакуумной системе в неверном состоянии");
            return;
        }

        flask.ConnectToVacuumSystem();
        LogExperimentStatus("Колба подключена к вакуумной системе");
    }

    /// <summary>
    /// Вызывается при открытии/закрытии крана
    /// </summary>
    public void OnValveStateChanged(bool isOpen)
    {
        flask.SetValveOpen(isOpen);
        LogExperimentStatus($"Кран колбы {(isOpen ? "открыт" : "закрыт")}");

        if (isOpen && vacuumPump.IsActive)
        {
            StartEvacuation();
        }
    }

    /// <summary>
    /// Вызывается при запуске/остановке вакуумного насоса
    /// </summary>
    public void OnPumpStateChanged(bool isActive)
    {
        vacuumPump.SetPumpActive(isActive);
        LogExperimentStatus($"Вакуумный насос {(isActive ? "запущен" : "остановлен")}");

        if (isActive && flask.IsValveOpen)
        {
            StartEvacuation();
        }
    }

    private void StartEvacuation()
    {
        if (currentState != ExperimentState.WeighingInitial) return;

        currentState = ExperimentState.Evacuating;
        LogExperimentStatus("Начата откачка воздуха из колбы");
        
        // Симуляция процесса откачки
        StartCoroutine(EvacuationProcess());
    }

    private System.Collections.IEnumerator EvacuationProcess()
    {
        float evacuationTime = 5f; // Время откачки в секундах
        float elapsedTime = 0f;
        float startPressure = initialPressure;
        float targetPressure = 100f; // Минимальное давление в Па

        while (elapsedTime < evacuationTime)
        {
            if (!vacuumPump.IsActive || !flask.IsValveOpen) yield break;

            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / evacuationTime;
            vacuumPressure = Mathf.Lerp(startPressure, targetPressure, progress);
            
            vacuumGauge.SetPressure(vacuumPressure);
            UpdateFlaskAirMass();
            
            yield return null;
        }

        LogExperimentStatus($"Откачка завершена. Давление P₂ = {vacuumPressure:F2} Па");
        OnEvacuationCompleted();
    }

    private void UpdateFlaskAirMass()
    {
        // Обновление массы воздуха в колбе в реальном времени (для визуализации)
        currentTemperature = thermometer.GetTemperature();
        float currentAirMass = CalculateAirMass(flask.IsValveOpen ? vacuumPressure : initialPressure);
        flask.UpdateAirMass(currentAirMass);
    }

    /// <summary>
    /// Вызывается после завершения откачки
    /// </summary>
    private void OnEvacuationCompleted()
    {
        flask.SetValveOpen(false); // Закрываем кран
        LogExperimentStatus("Кран закрыт, давление в колбе зафиксировано");
        
        // Автоматическое отключение от системы
        flask.DisconnectFromVacuumSystem();
        LogExperimentStatus("Колба отсоединена от вакуумной системы");
    }

    /// <summary>
    /// Вызывается для выполнения расчетов
    /// </summary>
    public void PerformCalculations()
    {
        if (currentState != ExperimentState.WeighingVacuum)
        {
            LogExperimentStatus("Ошибка: не все измерения выполнены");
            return;
        }

        currentTemperature = thermometer.GetTemperature();
        
        float molarMass = CalculateMolarMass();
        float density = CalculateAirDensity(initialPressure, molarMass);
        
        LogExperimentStatus($"Рассчитана молярная масса воздуха: {molarMass:F6} кг/моль");
        LogExperimentStatus($"Рассчитана плотность воздуха: {density:F4} кг/м³");
        
        currentState = ExperimentState.Completed;
        LogExperimentStatus("Эксперимент успешно завершен");
    }

    private float CalculateMolarMass()
    {
        // M = ((m₁ - m₂) / (P₁ - P₂)) * R * T / V
        float massDifference = initialMass - vacuumMass;
        float pressureDifference = initialPressure - vacuumPressure;
        
        if (Mathf.Abs(pressureDifference) < 0.001f)
        {
            Debug.LogError("Разность давлений слишком мала для расчетов");
            return 0f;
        }

        return (massDifference / pressureDifference) * gasConstant * currentTemperature / knownVolume;
    }

    private float CalculateAirMass(float pressure)
    {
        // Вспомогательный расчет текущей массы воздуха
        // m = (P * V * M) / (R * T) - где M предполагаемая молярная масса
        float assumedMolarMass = 0.029f; // Примерное значение для воздуха
        return (pressure * knownVolume * assumedMolarMass) / (gasConstant * currentTemperature);
    }

    private float CalculateAirDensity(float pressure, float molarMass)
    {
        // ρ = P * M / (R * T)
        return (pressure * molarMass) / (gasConstant * currentTemperature);
    }

    private float GetAtmosphericPressure()
    {
        // Для симуляции используем стандартное атмосферное давление
        // В реальном приложении можно учитывать высоту над уровнем моря
        return 101325f; // Па
    }

    private void LogExperimentStatus(string message)
    {
        Debug.Log($"[Эксперимент] {message}");
    }

    /// <summary>
    /// Сброс эксперимента к начальному состоянию
    /// </summary>
    public void ResetExperiment()
    {
        initialMass = 0f;
        vacuumMass = 0f;
        vacuumPressure = GetAtmosphericPressure();
        currentState = ExperimentState.NotStarted;
        
        flask.ResetFlask();
        vacuumPump.ResetPump();
        vacuumGauge.ResetGauge();
        scale.ResetScale();
        
        LogExperimentStatus("Эксперимент сброшен к начальному состоянию");
    }

    // Для отладки в редакторе
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        InitializeComponents();
    }
}