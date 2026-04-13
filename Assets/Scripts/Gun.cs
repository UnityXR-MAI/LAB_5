using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [HideInInspector]
    public GameObject Bullet;
    [SerializeField]
    private Transform _muzzle;
    [SerializeField]
    private bool _hitscan = false;
    private bool _canShoot = true;
    private int _bullets = 0;

    private void Start()
    {
        Player.instance.Shooting.AddListener(Shoot);
    }

    private void Shoot(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started)
        {
            if (_hitscan)
            {
                Physics.Raycast(_muzzle.position, _muzzle.transform.forward, out RaycastHit info);
                if (info.collider.CompareTag("destructable"))
                {
                    Destroy(info.collider.gameObject);
                }
            } 
            else
            {
                if (Bullet != null && _muzzle != null)
                {
                    Instantiate(Bullet, _muzzle.position, transform.parent.rotation);
                }
            }

            _bullets++;
            ShowBullet.OnAmmmoChange.Invoke(_bullets);
        }
    }
}