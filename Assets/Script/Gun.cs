using UnityEngine;
using System.Collections;

public class Gun : MonoBehaviour
{
    public float reloadTime=1f;
    public float fireRate =0.15f;
    public int magSize=20;
    public float bulletSpeed = 30f;
    public GameObject dropedWeapon;
  


    public GameObject bullet;
    public Transform bulletSpawnPoint;
    public float recoilDistance=0.1f;
    public float recoilSpeed=15f;
    public GameObject weaponFlash;

    public AudioClip ShootingSFX;

    private int currentAmmo;
    private bool isReloading =false;
    private float nextTimeToFire=0f;


    private Quaternion initalRotation;
    private Vector3 initalPosition;
    private Vector3 reloadRotationOffset= new Vector3(66,50,50);
   
    void Start()
    {
        currentAmmo=magSize;
        initalRotation=transform.localRotation;
        initalPosition =transform.localPosition;
    }
    public void Shoot()
{
    if (isReloading || Time.time < nextTimeToFire)
        return;

    if (currentAmmo <= 0)
    {
        StartCoroutine(Reload());
        return;
    }

    AudioManager.Instance.PlaySFX(ShootingSFX,0.25f);

    Camera aimCamera = GetComponentInParent<Camera>();
    if (aimCamera == null)
        aimCamera = Camera.main;

    if (aimCamera == null || bulletSpawnPoint == null || bullet == null)
    {
        Debug.LogError("Gun मा camera, Bullet Spawn Point वा Bullet भेटिएन।", this);
        return;
    }

    if (!bullet.TryGetComponent<Bullet>(out var bulletPrefab))
    {
        Debug.LogError("RiffleBullet prefab को मुख्य object मा Bullet.cs जोड।", bullet);
        return;
    }
    // Screen को बीचमा रहेको aim बाट अगाडि हेर्ने।
Ray aimRay = aimCamera.ViewportPointToRay(
    new Vector3(0.5f, 0.5f, 0f)
);

// केही भेटिएन भने टाढाको बिन्दुलाई target मान्ने।
Vector3 targetPoint = aimRay.GetPoint(1000f);

// Aim अगाडि collider भएको वस्तु भेटिए त्यसलाई target बनाउने।
if (Physics.Raycast(
    aimRay,
    out RaycastHit hit,
    1000f,
    Physics.DefaultRaycastLayers,
    QueryTriggerInteraction.Ignore))
{
    targetPoint = hit.point;
}

// बन्दुकको मुखबाट target तिर गोली पठाउने।
Vector3 direction =
    (targetPoint - bulletSpawnPoint.position).normalized;



    Bullet firedBullet = Instantiate(  bulletPrefab,bulletSpawnPoint.position,Quaternion.LookRotation(direction));

    firedBullet.Launch(direction, bulletSpeed);

    currentAmmo--;
    nextTimeToFire = Time.time + fireRate;

    if (weaponFlash != null)
    {
        Instantiate(weaponFlash, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
    }

    StopCoroutine(nameof(Recoil));
    StartCoroutine(nameof(Recoil));
}


    IEnumerator Reload()
    {
        isReloading = true;
        Quaternion targetRotation = Quaternion.Euler(initalRotation.eulerAngles + reloadRotationOffset);
        float halfReload = reloadTime / 2f;
        float t = 0f;

        while(t<halfReload)
        {
            t+=Time.deltaTime;
            transform.localRotation=Quaternion.Slerp(targetRotation,initalRotation,t/halfReload);
            yield return null;
        }

        t=0f;
        while(t<halfReload)
        {
            t+=Time.deltaTime;
            transform.localRotation=Quaternion.Slerp(targetRotation,initalRotation,t/halfReload);
            yield return null;
            
        }

        currentAmmo=magSize;
        isReloading=false;


    }

    public void TryReload()
    {
        if(isReloading)return;
        if(currentAmmo==magSize)return;

        StartCoroutine(Reload());
    }
    private IEnumerator Recoil()
    {
        Vector3 recoilTarget=initalPosition +new Vector3(recoilDistance,0,0);
        float t=0f;
         while(t<1f)
        {
           t += Time.deltaTime * recoilSpeed;
            transform.localPosition=Vector3.Lerp(initalPosition,recoilTarget,t);
            yield return null;
        }

        t=0f;
         while(t<1f)
        {
            t+=Time.deltaTime * recoilSpeed;
            transform.localPosition=Vector3.Lerp(recoilTarget,initalPosition,t);
            yield return null;

        }

        transform.localPosition=initalPosition; 

    }
    public void Drop()
    {
            Instantiate(dropedWeapon,transform.position,transform.rotation);
            Destroy(gameObject);
    }

}
