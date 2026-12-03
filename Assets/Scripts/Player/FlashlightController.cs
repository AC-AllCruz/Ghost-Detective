using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    private Light flashlight;

    public bool IsUVMode => Input.GetMouseButton(1);

    [Header("Flashlight Colors")]
    public Color NormalColor;
    public Color UVColor; //7401FF

    [Header("Energy Settings")]
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float currentEnergy;
    [SerializeField] private float drainRate = 20f;
    [SerializeField] private float rechargeRate = 10f;

    [Header("Overheat Settings")]
    [SerializeField]
    [Range(0f, 1f)]
    private float recoverThreshold = 0.25f;
    private bool isOverheated;

    public float CurrentEnergy => currentEnergy;
    public float MaxEnergy => maxEnergy;

    private void Awake()
    {
        flashlight = GetComponent<Light>();
    }
    private void Start()
    {
        currentEnergy = maxEnergy;
    }
    private void Update()
    {
        HandleFlashlightToggle();
        HandleEnergy();

        bool canUseUV = IsUVActive();
        // Update the flashlight color based on the mode
        flashlight.color = canUseUV
            ? UVColor 
            : NormalColor;       
    }

    private void HandleFlashlightToggle()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isOverheated) return;

            flashlight.enabled = !flashlight.enabled;
        }
    }
    private void HandleEnergy()
    {
        bool usingUV = flashlight.enabled && IsUVMode && !isOverheated;

        if (usingUV)
        {
            currentEnergy -= drainRate * Time.deltaTime;
        }
        else
        {
            currentEnergy += rechargeRate * Time.deltaTime;
        }

        currentEnergy = Mathf.Clamp( currentEnergy, 0f, maxEnergy);

        // หมดแบต
        if (!isOverheated && currentEnergy <= 0f)
        {
            currentEnergy = 0f;

            isOverheated = true;

            flashlight.enabled = false;

            Debug.Log("UV Battery Empty");
            UIMamager.Instance.ShowDialogue("Battery died out of nowhere... give it a second to recharge.", 2f);
        }

        // ปลดล็อกเมื่อชาร์จกลับมา
        if (isOverheated && currentEnergy >= maxEnergy * recoverThreshold)
        {
            isOverheated = false;

            Debug.Log("UV Battery Recovered");
        }
    }

    public bool IsUVActive()
    {
        if (isOverheated) return false;

        return flashlight.enabled && IsUVMode && currentEnergy > 0f;
    }
}

