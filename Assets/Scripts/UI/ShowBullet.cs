using System;
using UnityEngine;
using UnityEngine.Events;

public class ShowBullet : MonoBehaviour
{
    private TMPro.TMP_Text _text;
    public static UnityEvent<int> OnAmmmoChange = new();

    private void Awake()
    {
        _text = GetComponent<TMPro.TMP_Text>();
    }

    private void Start()
    {
        OnAmmmoChange.AddListener(ChangeAmmoCount);
    }

    private void ChangeAmmoCount(int count)
    {
        _text.text = count.ToString();
    }
}
