using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VacuumPumpController : MonoBehaviour
{
    [SerializeField] private AudioSource pumpSound;
    [SerializeField] private ParticleSystem pumpParticles;

    private bool isActive = false;

    public bool IsActive => isActive;

    public void SetPumpActive(bool active)
    {
        isActive = active;
        
        if (pumpSound != null)
        {
            if (active && !pumpSound.isPlaying) pumpSound.Play();
            else if (!active && pumpSound.isPlaying) pumpSound.Stop();
        }
        
        if (pumpParticles != null)
        {
            if (active) pumpParticles.Play();
            else pumpParticles.Stop();
        }
        
        Debug.Log($"[Насос] {(active ? "Активирован" : "Деактивирован")}");
    }

    public void ResetPump()
    {
        SetPumpActive(false);
    }
}
