using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleController : MonoBehaviour
{
    [SerializeField] private TextMesh displayText;
    [SerializeField] private float measurementPrecision = 0.0001f;

    private FlaskController currentFlask;
    private bool isFlaskOnScale = false;

    public bool IsFlaskOnScale => isFlaskOnScale;

    private void OnTriggerEnter(Collider other)
    {
        FlaskController flask = other.GetComponentInParent<FlaskController>();
        if (flask != null)
        {
            currentFlask = flask;
            isFlaskOnScale = true;
            UpdateDisplay();
            Debug.Log("[Весы] Колба размещена на весах");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        FlaskController flask = other.GetComponentInParent<FlaskController>();
        if (flask == currentFlask)
        {
            currentFlask = null;
            isFlaskOnScale = false;
            UpdateDisplay();
            Debug.Log("[Весы] Колба снята с весов");
        }
    }

    private void Update()
    {
        if (isFlaskOnScale && currentFlask != null)
        {
            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        if (displayText == null) return;
        
        float mass = isFlaskOnScale ? currentFlask.TotalMass : 0f;
        displayText.text = $"{mass:F6} кг";
    }

    public float GetCurrentMass()
    {
        if (!isFlaskOnScale || currentFlask == null) return 0f;
        
        // Добавляем небольшую случайную погрешность для реалистичности
        float error = UnityEngine.Random.Range(-measurementPrecision, measurementPrecision);
        return currentFlask.TotalMass + error;
    }

    public void ResetScale()
    {
        currentFlask = null;
        isFlaskOnScale = false;
        UpdateDisplay();
        Debug.Log("[Весы] Сброшены");
    }
}
