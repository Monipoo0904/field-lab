using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The pop-up that shows a species' name, picture and fact.
// Put this on the FactCard panel.
public class FactCard : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text factText;
    public Image pictureImage;   // optional
    public Button closeButton;

    Action onClosed;
    bool wired;

    public bool IsOpen => gameObject.activeSelf;

    public void Show(Species s, Action closed)
    {
        if (!wired)
        {
            closeButton.onClick.AddListener(Close);
            wired = true;
        }

        titleText.text = s.speciesName;
        factText.text = s.fact;

        if (pictureImage)
        {
            pictureImage.sprite = s.Picture;
            pictureImage.preserveAspect = true;
            pictureImage.enabled = s.Picture != null;
        }

        onClosed = closed;
        gameObject.SetActive(true);
        transform.SetAsLastSibling(); // draw on top of everything
    }

    public void Close()
    {
        gameObject.SetActive(false);
        Action callback = onClosed;
        onClosed = null;
        callback?.Invoke();
    }
}
