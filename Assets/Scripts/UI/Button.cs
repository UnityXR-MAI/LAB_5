using UnityEngine;
using DG.Tweening;

public class Button : MonoBehaviour
{
    int _count = 0;
    [SerializeField] private Transform[] _target;
    [SerializeField] private Ease _ease;
    [SerializeField] private Ease _easeRotate;

    float _n = 0;

    private void Awake()
    {
        DOVirtual.Float(0, 15, 5f, x =>
        {
            _n = x;
        }).SetLoops(-1, LoopType.Yoyo);
    }

    private void Update()
    {
        Debug.Log(_n);
    }

    public void StartThings(int times)
    {
        _count += times;
        Debug.Log($"Pressed {_count} times");

        /*_target.DOLocalMove(Vector3.right * 200, 2).SetLoops(-1, LoopType.Yoyo).SetEase(_ease);*/

        var sequence = DOTween.Sequence();

        foreach ( var t in _target)
        {
            sequence.Append(t.DOMoveX(1000, 1).SetEase(_ease));
        }

        sequence.OnComplete(() =>
        {
            foreach (Transform t in _target)
            {
                t.DOScale(Vector3.zero, 1).SetEase(Ease.InBounce);
            }
        });
    }
}
