using UnityEngine;
using System.Collections;

public class FlickerLight : MonoBehaviour
{
    [Header("References")]
    public Light targetLight;
    public Renderer bulbRenderer;

    [Header("Settings")]
    public float minIntensity = 0f;
    public float maxIntensity = 8f;

    [Header("Timing")]
    public float minOn = 0.05f;
    public float maxOn = 1f;
    public float minOff = 0.1f;
    public float maxOff = 0.8f;

    [Range(0f, 1f)]
    public float stutterChance = 0.6f;

    private Material bulbMat;
    private Color baseEmissionColor;

    void Start()
    {
        if (targetLight == null) targetLight = GetComponent<Light>();

        if (bulbRenderer != null)
        {
            bulbMat = bulbRenderer.material;
            baseEmissionColor = bulbMat.GetColor("_EmissionColor");
        }

        StartCoroutine(FlickerRoutine());
    }

    IEnumerator FlickerRoutine()
    {
        while (true)
        {
            if (Random.value < stutterChance)
            {
                int bursts = Random.Range(3, 8);
                for (int i = 0; i < bursts; i++)
                {
                    SetLightState(true, Random.Range(0.4f, 1f));
                    yield return new WaitForSeconds(Random.Range(0.02f, 0.08f));

                    SetLightState(false, 0f);
                    yield return new WaitForSeconds(Random.Range(0.02f, 0.1f));
                }
            }

            else
            {
                SetLightState(true, 1f);
                yield return new WaitForSeconds(Random.Range(minOn, maxOn));

                SetLightState(false, 0f);
                yield return new WaitForSeconds(Random.Range(minOff, maxOff));
            }
        }
    }

    void SetLightState(bool isOn, float strengthMultiplier)
    {
        float intensity = isOn ? maxIntensity * strengthMultiplier : minIntensity;

        if (targetLight != null)
        {
            targetLight.intensity = intensity;
        }

        if (bulbMat != null)
        {
            float ratio = maxIntensity > 0 ? (intensity / maxIntensity) : 0f;
            bulbMat.SetColor("_EmissionColor", baseEmissionColor * ratio);
        }
    }
}
