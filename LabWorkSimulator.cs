using UnityEngine;
using System;
using System.Collections;
using System.Reflection;

/// <summary>
/// Комплексный тестер лабораторной работы с симуляцией выполнения
/// Нажмите клавишу 'T' для запуска полной симуляции
/// </summary>
public class LabWorkSimulator : MonoBehaviour
{
    [Header("Основные компоненты")]
    [SerializeField] private AirMolarMassExperiment experiment;
    [SerializeField] private FlaskController flask;
    [SerializeField] private VacuumPumpController pump;
    [SerializeField] private VacuumGaugeController gauge;
    [SerializeField] private ScaleController scale;
    [SerializeField] private ThermometerController thermometer;
    
    [Header("Настройки теста")]
    [SerializeField] private KeyCode testKey = KeyCode.T;
    [SerializeField] private bool autoRunOnStart = false;
    [SerializeField] private float stepDelay = 1.5f;
    [SerializeField] private float evacuationTime = 3f;
    
    [Header("Тестовые данные")]
    [SerializeField] private float testInitialMass = 0.5005f;
    [SerializeField] private float testVacuumMass = 0.5000f;
    [SerializeField] private float testVolume = 0.001f;
    [SerializeField] private float testTemperature = 293.15f;
    [SerializeField] private float atmosphericPressure = 101325f;
    [SerializeField] private float vacuumPressure = 100f;
    
    private bool isTesting = false;
    private string currentStep = "Ожидание";

    private void Start()
    {
        InitializeComponents();
        
        if (autoRunOnStart)
        {
            StartCoroutine(RunCompleteSimulation());
        }
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(testKey) && !isTesting)
        {
            StartCoroutine(RunCompleteSimulation());
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha1)) SimulateStep1();
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SimulateStep2();
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SimulateStep3();
        else if (Input.GetKeyDown(KeyCode.Alpha4)) SimulateStep4();
        else if (Input.GetKeyDown(KeyCode.Alpha5)) SimulateStep5();
        else if (Input.GetKeyDown(KeyCode.Alpha6)) SimulateStep6();
        else if (Input.GetKeyDown(KeyCode.R)) ResetExperiment();
    }
    
    private void InitializeComponents()
    {
        if (experiment == null) experiment = FindObjectOfType<AirMolarMassExperiment>();
        if (flask == null) flask = FindObjectOfType<FlaskController>();
        if (pump == null) pump = FindObjectOfType<VacuumPumpController>();
        if (gauge == null) gauge = FindObjectOfType<VacuumGaugeController>();
        if (scale == null) scale = FindObjectOfType<ScaleController>();
        if (thermometer == null) thermometer = FindObjectOfType<ThermometerController>();
        
        Debug.Log("Тестовый симулятор инициализирован. Нажмите '" + testKey + "' для запуска.");
    }
    
    private IEnumerator RunCompleteSimulation()
    {
        if (isTesting) yield break;
        
        isTesting = true;
        Debug.Log("=== НАЧАЛО СИМУЛЯЦИИ ЛАБОРАТОРНОЙ РАБОТЫ ===");
        
        // Сброс эксперимента
        currentStep = "Сброс эксперимента";
        Debug.Log($"Шаг: {currentStep}");
        ResetExperiment();
        yield return new WaitForSeconds(stepDelay);
        
        // Шаг 1: Взвешивание колбы с воздухом
        currentStep = "Взвешивание колбы с воздухом";
        Debug.Log($"Шаг: {currentStep}");
        SimulateStep1();
        yield return new WaitForSeconds(stepDelay);
        
        // Шаг 2: Подключение к вакуумной системе
        currentStep = "Подключение к вакуумной системе";
        Debug.Log($"Шаг: {currentStep}");
        SimulateStep2();
        yield return new WaitForSeconds(stepDelay);
        
        // Шаг 3: Открытие крана
        currentStep = "Открытие крана колбы";
        Debug.Log($"Шаг: {currentStep}");
        SimulateStep3();
        yield return new WaitForSeconds(stepDelay);
        
        // Шаг 4: Запуск вакуумного насоса
        currentStep = "Запуск вакуумного насоса";
        Debug.Log($"Шаг: {currentStep}");
        SimulateStep4();
        
        // Имитация процесса откачки
        currentStep = "Процесс откачки воздуха";
        Debug.Log($"Шаг: {currentStep} ({evacuationTime} сек)");
        
        float startTime = Time.time;
        
        while (Time.time - startTime < evacuationTime)
        {
            float progress = (Time.time - startTime) / evacuationTime;
            float currentPressure = Mathf.Lerp(atmosphericPressure, vacuumPressure, progress);
            
            // Обновляем вакуумметр
            if (gauge != null)
            {
                MethodInfo setPressureMethod = typeof(VacuumGaugeController).GetMethod("SetPressure", 
                    BindingFlags.Public | BindingFlags.Instance);
                if (setPressureMethod != null) setPressureMethod.Invoke(gauge, new object[] { currentPressure });
            }
            
            // Обновляем массу воздуха в колбе
            if (flask != null)
            {
                float airMass = CalculateTestAirMass(currentPressure);
                MethodInfo updateAirMassMethod = typeof(FlaskController).GetMethod("UpdateAirMass",
                    BindingFlags.Public | BindingFlags.Instance);
                if (updateAirMassMethod != null) updateAirMassMethod.Invoke(flask, new object[] { airMass });
            }
            
            yield return null;
        }
        
        // Завершение откачки
        currentStep = "Завершение откачки";
        Debug.Log($"Шаг: {currentStep}");
        
        // Закрываем кран
        if (flask != null)
        {
            MethodInfo closeValveMethod = typeof(FlaskController).GetMethod("SetValveOpen",
                BindingFlags.Public | BindingFlags.Instance);
            if (closeValveMethod != null) closeValveMethod.Invoke(flask, new object[] { false });
        }
        
        // Останавливаем насос
        if (pump != null)
        {
            MethodInfo setPumpActiveMethod = typeof(VacuumPumpController).GetMethod("SetPumpActive",
                BindingFlags.Public | BindingFlags.Instance);
            if (setPumpActiveMethod != null) setPumpActiveMethod.Invoke(pump, new object[] { false });
        }
        
        // Устанавливаем финальное давление в эксперименте
        SetExperimentVacuumPressure(vacuumPressure);
        
        // Устанавливаем состояние эксперимента в Evacuating, чтобы следующий шаг сработал
        SetExperimentState("Evacuating");
        
        yield return new WaitForSeconds(stepDelay);
        
        // Шаг 5: Взвешивание колбы после откачки
        currentStep = "Взвешивание колбы после откачки";
        Debug.Log($"Шаг: {currentStep}");
        SimulateStep5();
        yield return new WaitForSeconds(stepDelay);
        
        // Шаг 6: Выполнение расчетов
        currentStep = "Выполнение расчетов";
        Debug.Log($"Шаг: {currentStep}");
        SimulateStep6();
        yield return new WaitForSeconds(stepDelay);
        
        // Завершение симуляции
        currentStep = "Симуляция завершена";
        Debug.Log($"=== {currentStep} ===");
        Debug.Log("Результаты доступны в консоли Unity");
        
        isTesting = false;
    }
    
    private void SimulateStep1()
    {
        // Устанавливаем начальную массу в эксперименте
        SetExperimentInitialMass(testInitialMass);
        
        // Устанавливаем атмосферное давление в эксперименте
        SetExperimentInitialPressure(atmosphericPressure);
        
        // Устанавливаем начальное состояние
        SetExperimentState("WeighingInitial");
        
        // Обновляем массу в колбе
        if (flask != null)
        {
            float airMass = CalculateTestAirMass(atmosphericPressure);
            MethodInfo updateAirMassMethod = typeof(FlaskController).GetMethod("UpdateAirMass",
                BindingFlags.Public | BindingFlags.Instance);
            if (updateAirMassMethod != null) updateAirMassMethod.Invoke(flask, new object[] { airMass });
        }
        
        // Вызываем метод для логирования
        if (experiment != null)
        {
            MethodInfo onFlaskPlacedMethod = typeof(AirMolarMassExperiment).GetMethod("OnFlaskPlacedOnScale",
                BindingFlags.Public | BindingFlags.Instance);
            if (onFlaskPlacedMethod != null) onFlaskPlacedMethod.Invoke(experiment, null);
        }
        
        Debug.Log($"m₁ = {testInitialMass:F6} кг (начальная масса колбы с воздухом)");
        Debug.Log($"P₁ = {atmosphericPressure:F2} Па (атмосферное давление)");
    }
    
    private void SimulateStep2()
    {
        if (experiment != null)
        {
            MethodInfo connectMethod = typeof(AirMolarMassExperiment).GetMethod("OnFlaskConnectedToVacuumSystem",
                BindingFlags.Public | BindingFlags.Instance);
            if (connectMethod != null) connectMethod.Invoke(experiment, null);
        }
        
        if (flask != null)
        {
            MethodInfo connectMethod = typeof(FlaskController).GetMethod("ConnectToVacuumSystem",
                BindingFlags.Public | BindingFlags.Instance);
            if (connectMethod != null) connectMethod.Invoke(flask, null);
        }
        
        Debug.Log("Колба подключена к вакуумной системе");
    }
    
    private void SimulateStep3()
    {
        if (experiment != null)
        {
            MethodInfo valveMethod = typeof(AirMolarMassExperiment).GetMethod("OnValveStateChanged",
                BindingFlags.Public | BindingFlags.Instance);
            if (valveMethod != null) valveMethod.Invoke(experiment, new object[] { true });
        }
        
        Debug.Log("Кран колбы открыт");
    }
    
    private void SimulateStep4()
    {
        if (experiment != null)
        {
            MethodInfo pumpMethod = typeof(AirMolarMassExperiment).GetMethod("OnPumpStateChanged",
                BindingFlags.Public | BindingFlags.Instance);
            if (pumpMethod != null) pumpMethod.Invoke(experiment, new object[] { true });
        }
        
        Debug.Log("Вакуумный насос запущен");
    }
    
    private void SimulateStep5()
    {
        // Устанавливаем массу после откачки
        SetExperimentVacuumMass(testVacuumMass);
        
        // Устанавливаем давление после откачки
        SetExperimentVacuumPressure(vacuumPressure);
        
        // Устанавливаем состояние эксперимента в WeighingVacuum
        SetExperimentState("WeighingVacuum");
        
        // Обновляем массу в колбе
        if (flask != null)
        {
            float airMass = CalculateTestAirMass(vacuumPressure);
            MethodInfo updateAirMassMethod = typeof(FlaskController).GetMethod("UpdateAirMass",
                BindingFlags.Public | BindingFlags.Instance);
            if (updateAirMassMethod != null) updateAirMassMethod.Invoke(flask, new object[] { airMass });
        }
        
        // Вызываем метод для логирования (это должно обновить состояние в эксперименте)
        if (experiment != null)
        {
            MethodInfo onFlaskPlacedMethod = typeof(AirMolarMassExperiment).GetMethod("OnFlaskPlacedOnScale",
                BindingFlags.Public | BindingFlags.Instance);
            if (onFlaskPlacedMethod != null) onFlaskPlacedMethod.Invoke(experiment, null);
        }
        
        Debug.Log($"m₂ = {testVacuumMass:F6} кг (масса колбы после откачки)");
        Debug.Log($"P₂ = {vacuumPressure:F2} Па (давление после откачки)");
        Debug.Log($"Δm = {testInitialMass - testVacuumMass:F6} кг (разность масс)");
        Debug.Log($"ΔP = {atmosphericPressure - vacuumPressure:F2} Па (разность давлений)");
    }
    
    private void SimulateStep6()
    {
        if (experiment != null)
        {
            MethodInfo calculateMethod = typeof(AirMolarMassExperiment).GetMethod("PerformCalculations",
                BindingFlags.Public | BindingFlags.Instance);
            if (calculateMethod != null) calculateMethod.Invoke(experiment, null);
        }
        else
        {
            PerformManualCalculations();
        }
    }
    
    private void PerformManualCalculations()
    {
        float m1 = testInitialMass;
        float m2 = testVacuumMass;
        float p1 = atmosphericPressure;
        float p2 = vacuumPressure;
        float R = 8.314462618f;
        float T = testTemperature;
        float V = testVolume;
        
        float massDifference = m1 - m2;
        float pressureDifference = p1 - p2;
        
        Debug.Log($"=== РАСЧЕТ РАЗНОСТИ ДАВЛЕНИЙ ===");
        Debug.Log($"P₁ = {p1:F2} Па");
        Debug.Log($"P₂ = {p2:F2} Па");
        Debug.Log($"ΔP = {pressureDifference:F2} Па");
        
        if (Mathf.Abs(pressureDifference) > 0.001f)
        {
            float molarMass = (massDifference / pressureDifference) * R * T / V;
            float density = (p1 * molarMass) / (R * T);
            
            Debug.Log("=== РЕЗУЛЬТАТЫ РАСЧЕТА ===");
            Debug.Log($"Молярная масса воздуха: {molarMass * 1000f:F3} г/моль");
            Debug.Log($"Плотность воздуха: {density:F4} кг/м³");
            Debug.Log($"Стандартное значение: 28.97 г/моль");
        }
        else
        {
            Debug.LogError("ОШИБКА: Разность давлений слишком мала для расчетов!");
            Debug.Log($"ΔP = {pressureDifference:F10} Па < 0.001 Па");
        }
    }
    
    private void ResetExperiment()
    {
        if (experiment != null)
        {
            MethodInfo resetMethod = typeof(AirMolarMassExperiment).GetMethod("ResetExperiment",
                BindingFlags.Public | BindingFlags.Instance);
            if (resetMethod != null) resetMethod.Invoke(experiment, null);
        }
        
        // Сбрасываем компоненты
        if (flask != null)
        {
            MethodInfo resetFlaskMethod = typeof(FlaskController).GetMethod("ResetFlask",
                BindingFlags.Public | BindingFlags.Instance);
            if (resetFlaskMethod != null) resetFlaskMethod.Invoke(flask, null);
        }
        
        if (pump != null)
        {
            MethodInfo resetPumpMethod = typeof(VacuumPumpController).GetMethod("ResetPump",
                BindingFlags.Public | BindingFlags.Instance);
            if (resetPumpMethod != null) resetPumpMethod.Invoke(pump, null);
        }
        
        if (gauge != null)
        {
            MethodInfo resetGaugeMethod = typeof(VacuumGaugeController).GetMethod("ResetGauge",
                BindingFlags.Public | BindingFlags.Instance);
            if (resetGaugeMethod != null) resetGaugeMethod.Invoke(gauge, null);
        }
        
        if (scale != null)
        {
            MethodInfo resetScaleMethod = typeof(ScaleController).GetMethod("ResetScale",
                BindingFlags.Public | BindingFlags.Instance);
            if (resetScaleMethod != null) resetScaleMethod.Invoke(scale, null);
        }
        
        Debug.Log("Эксперимент сброшен к начальному состоянию");
    }
    
    private float CalculateTestAirMass(float pressure)
    {
        float R = 8.314462618f;
        float assumedMolarMass = 0.029f;
        return (pressure * testVolume * assumedMolarMass) / (R * testTemperature);
    }
    
    // === Методы для установки полей в эксперименте через рефлексию ===
    
    private void SetExperimentField(string fieldName, object value)
    {
        if (experiment == null) return;
        
        FieldInfo field = typeof(AirMolarMassExperiment).GetField(fieldName,
            BindingFlags.NonPublic | BindingFlags.Instance);
        
        if (field != null)
        {
            field.SetValue(experiment, value);
            Debug.Log($"Установлено поле {fieldName} = {value}");
        }
        else
        {
            Debug.LogWarning($"Поле {fieldName} не найдено в AirMolarMassExperiment");
        }
    }
    
    private void SetExperimentState(string stateName)
    {
        if (experiment == null) return;
        
        // Получаем тип вложенного enum
        Type experimentType = typeof(AirMolarMassExperiment);
        Type enumType = experimentType.GetNestedType("ExperimentState", BindingFlags.NonPublic);
        
        if (enumType != null && enumType.IsEnum)
        {
            try
            {
                // Парсим значение enum
                object enumValue = Enum.Parse(enumType, stateName);
                FieldInfo stateField = experimentType.GetField("currentState", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                
                if (stateField != null)
                {
                    stateField.SetValue(experiment, enumValue);
                    Debug.Log($"Установлено состояние эксперимента: {stateName}");
                }
            }
            catch (ArgumentException)
            {
                Debug.LogWarning($"Состояние {stateName} не найдено в ExperimentState enum");
            }
        }
    }
    
    private void SetExperimentInitialMass(float mass)
    {
        SetExperimentField("initialMass", mass);
    }
    
    private void SetExperimentVacuumMass(float mass)
    {
        SetExperimentField("vacuumMass", mass);
    }
    
    private void SetExperimentInitialPressure(float pressure)
    {
        SetExperimentField("initialPressure", pressure);
    }
    
    private void SetExperimentVacuumPressure(float pressure)
    {
        SetExperimentField("vacuumPressure", pressure);
    }
    
    private void OnGUI()
    {
        if (!isTesting) return;
        
        GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.normal.textColor = Color.white;
        boxStyle.fontSize = 16;
        boxStyle.alignment = TextAnchor.MiddleCenter;
        
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.normal.textColor = Color.yellow;
        labelStyle.fontSize = 14;
        labelStyle.alignment = TextAnchor.MiddleCenter;
        
        GUI.Box(new Rect(10, 0, 300, 100), "СИМУЛЯЦИЯ ЛАБОРАТОРИИ", boxStyle);
        GUI.Label(new Rect(10, 50, 300, 40), $"Текущий шаг: {currentStep}", labelStyle);
        
        // Прогресс-бар
        GUI.Box(new Rect(10, 90, 300, 20), "");
        float progress = Mathf.PingPong(Time.time * 0.5f, 1f);
        GUI.Box(new Rect(10, 90, 300 * progress, 20), "");
    }
}