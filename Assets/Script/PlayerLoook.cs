using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLoook : MonoBehaviour
{

    public static PlayerLoook Instance;
  public float mouseSensitivity = 200f;
    public Transform cam;
    private Vector2 loookInput;
    private float xRotation =0f;
    private Vector2 lookInput;
    private float shakeDuration=0f;
    private float shakeMagnitude=0.1f;
    private float shakeFadeSpeed=1.5f;
    private Vector3 initalCamPos;
    private void Awake()
    {
        Instance=this;
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        initalCamPos = cam.localPosition;
    }

    void Update()
    {
         HandleMouseLook();
         HendleShake();
    }
    public void OnLook(InputValue value)
    {
        lookInput =value.Get<Vector2>();
    }
    void HandleMouseLook()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }
        float mouseX=lookInput.x*mouseSensitivity*Time.deltaTime;
        float mouseY=lookInput.y*mouseSensitivity*Time.deltaTime;
        
        xRotation-=mouseY;
        xRotation=Mathf.Clamp(xRotation,-90,90);

        cam.localRotation=Quaternion.Euler(xRotation,0f,0f);

        transform.Rotate(Vector3.up*mouseX);
        
    }
    void HendleShake()
    {
        if (shakeDuration > 0)
        {
            cam.localPosition=initalCamPos+Random.insideUnitSphere*shakeMagnitude;
            shakeDuration-=Time.deltaTime*shakeFadeSpeed;
        }
        else
        {
            cam.localPosition=initalCamPos;
        }
    }
    public void AddShake(float duration,float magnitude)
    {
        shakeDuration=duration;
        shakeMagnitude=magnitude;
    }


}
