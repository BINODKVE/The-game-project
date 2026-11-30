
using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    public Material higlightMaterial;
    public Material[] originalMaterials;

    private MeshRenderer[] meshRenderers;

    public GameObject weaponPrefer;
    public float lookRange = 3f;

    private Camera playerCam;
    private PlayerShooting player;
    private bool isLookedAt = false;

    void Start()
    {
        meshRenderers = GetComponentsInChildren<MeshRenderer>();
        originalMaterials = new Material[meshRenderers.Length];

        for (int i = 0; i < meshRenderers.Length; i++)
        {
            originalMaterials[i] = meshRenderers[i].material;
        }

        player = FindFirstObjectByType<PlayerShooting>();

        if (player == null)
        {
            Debug.LogError("PlayerShooting not found!");
            enabled = false;
            return;
        }

        playerCam = player.GetComponentInChildren<Camera>();

        if (playerCam == null)
        {
            Debug.LogError("Player Camera not found!");
            enabled = false;
            return;
        }
    }


    void Update()
    {
        Ray ray = new Ray(
            playerCam.transform.position,
            playerCam.transform.forward
        );

        Debug.DrawRay(
            ray.origin,
            ray.direction * lookRange,
            Color.red
        );

        if (Physics.Raycast(ray, out RaycastHit hit, lookRange))
        {
            if (hit.collider.GetComponentInParent<PickUp>() == this)
            {
                Debug.Log("GUN DETECTED!");

                if (!isLookedAt)
                {
                    SetLookedAt(true);
                }

                if (Keyboard.current != null &&
                    Keyboard.current.eKey.wasPressedThisFrame)
                {
                    OnPickUp();
                }

                return;
            }
        }

        if (isLookedAt)
        {
            SetLookedAt(false);
        }
    }


    void SetLookedAt(bool lookedAt)
    {
        isLookedAt = lookedAt;

        if (lookedAt)
        {
            foreach (MeshRenderer mr in meshRenderers)
            {
                if (mr != null && higlightMaterial != null)
                {
                    mr.material = higlightMaterial;
                }
            }
        }
        else
        {
            for (int i = 0; i < meshRenderers.Length; i++)
            {
                if (meshRenderers[i] != null)
                {
                    meshRenderers[i].material =
                        originalMaterials[i];
                }
            }
        }
    }

    public void OnPickUp()
    {
        Debug.Log("1. OnPickUp started");

        if (!isLookedAt)
        {
            Debug.Log("2. Gun is not looked at");
            return;
        }

        if (player == null)
        {
            Debug.LogError("3. PLAYER IS NULL");
            return;
        }

        if (weaponPrefer == null)
        {
            Debug.LogError("4. WEAPON PREFAB IS NULL");
            return;
        }

        if (player.gunHolder == null)
        {
            Debug.LogError("5. GUN HOLDER IS NULL");
            return;
        }

        Debug.Log("6. Everything is OK");

        // Drop the current gun
        player.OnDrop();

        if (player.gun != null)
        {
            Destroy(player.gun.gameObject);
        }

        Debug.Log("7. Creating weapon");

        GameObject newWeapon = Instantiate(
            weaponPrefer,
            player.gunHolder
        );

        Debug.Log("8. Weapon created");

        newWeapon.transform.localPosition = Vector3.zero;
        newWeapon.transform.localRotation = Quaternion.identity;

        Gun newGun = newWeapon.GetComponent<Gun>();

        if (newGun == null)
        {
            Debug.LogError("9. PREFAB HAS NO GUN SCRIPT!");
            Destroy(newWeapon);
            return;
        }

        player.gun = newGun;

        Debug.Log("10. PICKUP SUCCESS!");

        Destroy(gameObject);
    }
}
