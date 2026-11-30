using UnityEngine;

public class ShootController : MonoBehaviour
{
    public GameObject Player;
    public float TimeBetweenShooting = 1f; // The time in seconds between each shot
    public float range = 100f; // The maximum distance the ray can travel

    float timer; // A timer to keep track of the time since the last shot
    Ray shootRay;
    RaycastHit shootHit;
    int shootableMask; // A layer mask to filter out objects that can be shot
    LineRenderer gunLine;
    Light gunLight;
    float effectsDisplayTime = 1.2f; // The time in seconds that the effects will be displayed

    private InputSystem_Actions controls;

    void Awake()
    {
        shootableMask = LayerMask.GetMask("Shootable");
        gunLine = GetComponent<LineRenderer>();
        gunLight = GetComponent<Light>();
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= TimeBetweenShooting * effectsDisplayTime)
        {
            DisableEffects();
        }

        if (controls.Player.Attack.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Vector3 location = new Vector3(
            Player.transform.position.x,
            Player.transform.position.y + 1.1f,
            Player.transform.position.z
        );

        timer = 0f;
        gunLine.enabled = true;
        gunLight.enabled = true;
        shootRay.origin = location;
        shootRay.direction = transform.forward;
        gunLine.SetPosition(0, location);

        if (Physics.Raycast(shootRay, out shootHit, range, shootableMask))
        {
            GameObject hitObject = shootHit.collider.gameObject;
            PlayerController playerController = Player.GetComponent<PlayerController>();

            if (playerController != null && hitObject.CompareTag("Collectable"))
            {
                // Cuenta el cubo igual que si el jugador lo hubiera tocado
                playerController.Collect(hitObject);
            }
            else
            {
                Destroy(hitObject);
            }
            gunLine.SetPosition(1, shootHit.point);
        }
        else
        {
            Debug.Log("No se impacto con ningun objeto");
            gunLine.SetPosition(1, shootRay.origin + shootRay.direction * range);
        }
    }

    void DisableEffects()
    {
        gunLine.enabled = false;
        gunLight.enabled = false;
    }
}
