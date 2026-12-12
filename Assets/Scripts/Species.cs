using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Put this on each hidden animal or plant.
// The object needs an Image (the species picture) and a Button.
[RequireComponent(typeof(Image), typeof(Button))]
public class Species : MonoBehaviour
{
    [Header("Field guide entry")]
    public string speciesName = "New Species";
    [TextArea(2, 5)] public string fact;

    [Header("Look")]
    [Tooltip("How see-through the species is before it's found (0 = invisible, 1 = solid).")]
    [Range(0f, 1f)] public float hiddenAlpha = 0.6f;
    [Tooltip("Optional: a checkmark child object that appears once found.")]
    public GameObject foundMark;

    public bool Found { get; private set; }
    public Sprite Picture => image ? image.sprite : null;

    Image image;
    Vector3 baseScale;
    bool pulsing;

    void Awake()
    {
        image = GetComponent<Image>();
        baseScale = transform.localScale;
        GetComponent<Button>().onClick.AddListener(OnTapped);

        SetAlpha(hiddenAlpha);
        if (foundMark) foundMark.SetActive(false);
    }

    void OnTapped()
    {
        if (Found || !GameManager.Instance.CanTap) return;

        Found = true;
        SetAlpha(1f);
        if (foundMark) foundMark.SetActive(true);
        GameManager.Instance.OnSpeciesFound(this);
    }

    // Called by the hint button: the species pulses 3 times.
    public void PlayHint()
    {
        if (!pulsing && !Found) StartCoroutine(Pulse());
    }

    IEnumerator Pulse()
    {
        pulsing = true;
        for (int i = 0; i < 3; i++)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime * 3f)
            {
                transform.localScale = baseScale * (1f + 0.3f * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
        }
        transform.localScale = baseScale;
        pulsing = false;
    }

    void SetAlpha(float a)
    {
        Color c = image.color;
        c.a = a;
        image.color = c;
    }
}
