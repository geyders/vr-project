using UnityEngine;

public class FlickeringLight : MonoBehaviour
{
    [SerializeField] private Light lampLight;
    [SerializeField] private Renderer lampRenderer;
    [SerializeField] private AudioSource flickerSound;
    [SerializeField] private Color emissionColor = new Color(1f, 0.95f, 0.8f);
    [SerializeField] private float minOnTime = 1.5f;
    [SerializeField] private float maxOnTime = 5f;
    [SerializeField] private int minBlinks = 2;
    [SerializeField] private int maxBlinks = 6;
    [SerializeField] private float blinkSpeed = 0.06f;

    private float baseIntensity;
    private Material lampMaterial;

    private void Start()
    {
        baseIntensity = lampLight.intensity;
        if (lampRenderer != null) lampMaterial = lampRenderer.material;
        StartCoroutine(FlickerRoutine());
    }

    private System.Collections.IEnumerator FlickerRoutine()
    {
        while (true)
        {
            SetState(true);
            yield return new WaitForSeconds(Random.Range(minOnTime, maxOnTime));

            if (flickerSound != null) flickerSound.Play();

            int blinks = Random.Range(minBlinks, maxBlinks + 1);
            for (int i = 0; i < blinks; i++)
            {
                SetState(false);
                yield return new WaitForSeconds(Random.Range(blinkSpeed * 0.5f, blinkSpeed * 2f));
                SetState(true);
                yield return new WaitForSeconds(Random.Range(blinkSpeed * 0.5f, blinkSpeed * 2f));
            }
        }
    }

    private void SetState(bool on)
    {
        lampLight.intensity = on ? baseIntensity : 0f;

        if (lampMaterial != null)
        {
            lampMaterial.EnableKeyword("_EMISSION");
            lampMaterial.SetColor("_EmissionColor", on ? emissionColor * 2f : Color.black);
        }
    }
}