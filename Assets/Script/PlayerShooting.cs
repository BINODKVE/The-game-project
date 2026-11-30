using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public Gun gun;
    public Transform gunHolder;
    private bool isHoldingShoot = false;

    void OnShoot()
    {
        isHoldingShoot = true;
    }

    void OnShootRelease()
    {
        isHoldingShoot = false;
    }

    void OnReload()
    {
        if(gun != null)
        {
            gun.TryReload();
        }
    }

    public void OnPickUp()
    {
        Ray ray = new Ray(
            Camera.main.transform.position,
            Camera.main.transform.forward
        );

        if(Physics.Raycast(ray, out RaycastHit hit, 3f))
        {
            PickUp pickup = hit.collider.GetComponentInParent<PickUp>();

            if(pickup != null)
            {
                pickup.OnPickUp();
            }
        }
    }

    void Start()
  {
    if(gunHolder != null && Camera.main != null)
    {
        gunHolder.SetParent(Camera.main.transform);
        gunHolder.localPosition = new Vector3(0.3f, -0.3f, 0.5f);
       gunHolder.localRotation = Quaternion.Euler(0f, 90f, 0f);
    }
  }

    void Update()
    {
        if(isHoldingShoot && gun != null)
        {
            gun.Shoot();
        }
    }
    public void OnDrop()
    {
        if (gun!=null)
        {
            gun.Drop();
            gun=null;
        }
    }
}