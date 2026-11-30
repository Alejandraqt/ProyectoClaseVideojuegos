using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public float speed;

    private InputSystem_Actions controls;
    private Rigidbody rb;
    private AudioSource audioCollected;

    private Vector2 moveInput;

    public Transform particles;
    private ParticleSystem particlesSystem;
    
    private Vector3 position; 

    private int counter;

    public TextMeshProUGUI textCounter;
    public TextMeshProUGUI winText;

//PARCIAL CUBES
    public GameObject disappearingCube;

    public GameObject blinkingCube;
    

    private Color[] blinkColors = { Color.green, Color.black, Color.red, Color.white, Color.blue };
    private int colorIndex;
    private Coroutine blinkCoroutine;
    
    private Animator anim;

    public GameObject power;

    void Awake()
    {
        controls = new InputSystem_Actions();

        controls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        anim = GetComponent<Animator>();
        controls.Player.Attack.ApplyBindingOverride("<Keyboard>/leftCtrl");
        
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void Start()
    {
      //  rb = GetComponent<Rigidbody>();
        winText.text = "";

        particlesSystem = particles.GetComponent<ParticleSystem>();

        particlesSystem.Stop();
        audioCollected = GetComponent<AudioSource>();
        
        textCounter.text = "Counter: "+counter.ToString();

        StartCoroutine(DisappearAfterTime(disappearingCube, 3f));

        blinkCoroutine = StartCoroutine(Blink(blinkingCube));

    }

    void Update()
    {
        if (controls.Player.Attack.WasPressedThisFrame())
        {
            Animar();
        }
    }

    void OnDisable()
    {

        controls.Disable();

    }
/*
    void FixedUpdate()
    {

        Vector3 movement = new Vector3(

            moveInput.x,

            0.0f,

            moveInput.y

        );

        rb.AddForce(movement * speed);

    }
*/
    void OnTriggerEnter(Collider other)
    {
        Collect(other.gameObject);
    }

    // Se llama al tocar un cubo y también al dispararle (desde ShootController)
    public void Collect(GameObject other)
    {
        if (other.CompareTag("Collectable")){

            position = other.gameObject.transform.position;
            particles.position = position;
            particlesSystem = particles.GetComponent<ParticleSystem>();
            particlesSystem.Play();

            counter = counter + 1;
            textCounter.text = "Counter: "+counter.ToString();
                if (counter >= 8)
                            {
                                winText.text = "You Win!";
                            }
            //audioCollect.Play();
            other.gameObject.SetActive(false);

            if (other.gameObject == blinkingCube)
            {
                StopCoroutine(blinkCoroutine);
            }

            StartCoroutine(StopParticles(particlesSystem));

        }else{    

        }
    }

    public IEnumerator StopParticles (ParticleSystem particleSystem)
    {
        yield return new WaitForSecondsRealtime(5f);
        particleSystem.Stop();
    }

    public IEnumerator DisappearAfterTime (GameObject cube, float delay)
    {
        yield return new WaitForSeconds(delay);
        cube.SetActive(false);
    }

    public IEnumerator Blink (GameObject cube)
    {
        Renderer cubeRenderer = cube.GetComponent<Renderer>();

        while (true)
        {           
            cubeRenderer.material.color = Color.yellow;
            cube.SetActive(false);

            yield return new WaitForSeconds(5f);
            cube.SetActive(true);
            
            //cube.SetActive(true);  
            //yield return new WaitForSeconds(5f);
            //cube.SetActive(true);
        }
    }

    void Animar()
    {
        StartCoroutine(RestartAnimation());
    }

    public IEnumerator RestartAnimation()
    {
        anim.SetBool("isSendingMagic", true);
        yield return new WaitForSeconds(1.0f);
        power.transform.position = transform.position;
        power.SendMessage("Shoot");
        anim.SetBool("isSendingMagic", false);
    }

} 