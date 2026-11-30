using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MagicSpellController : MonoBehaviour
{
    public string animationTrigger = "castSpell";

    public GameObject spellPrefab;

    public Vector3 offset = new Vector3(0f, 0.1f, 0f);

    public float emitDuration = 7f;

    private Animator anim;
    private InputAction spellAction;

    private GameObject currentSpell;
    private Coroutine spellCoroutine;

    void Awake()
    {
        anim = GetComponent<Animator>();
        spellAction = new InputAction("Spell", InputActionType.Button, "<Keyboard>/q");
    }

    void OnEnable()
    {
        spellAction.Enable();
    }

    void OnDisable()
    {
        spellAction.Disable();
    }

    void OnDestroy()
    {
        spellAction.Dispose();
    }

    void Update()
    {
        if (spellAction.WasPressedThisFrame())
        {
            CastSpell();
        }
    }

    void CastSpell()
    {
        // Lanzar la animación
        anim.SetTrigger(animationTrigger);

        // Si había un hechizo anterior todavía activa, se elimina para reiniciar el ciclo
        if (spellCoroutine != null)
        {
            StopCoroutine(spellCoroutine);
        }
        if (currentSpell != null)
        {
            Destroy(currentSpell);
        }

        // Crear una instancia nueva del prefab alrededor del personaje
        currentSpell = Instantiate(spellPrefab, transform);
        currentSpell.transform.localPosition = offset;
        currentSpell.transform.localRotation = Quaternion.identity;

        spellCoroutine = StartCoroutine(SpellLifecycle(currentSpell));
    }

    IEnumerator SpellLifecycle(GameObject spell)
    {
        ParticleSystem[] systems = spell.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem ps in systems)
        {
            ps.Play();
        }

        // Emitir durante 7 segundos
        yield return new WaitForSeconds(emitDuration);

        // Dejar de emitir 
        foreach (ParticleSystem ps in systems)
        {
            ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        // Esperar a que no quede ninguna partícula viva
        while (AnyAlive(systems))
        {
            yield return null;
        }

        // Eliminar el objeto por completo: no queda ningún rastro en la escena
        Destroy(spell);
        currentSpell = null;
        spellCoroutine = null;
    }

    bool AnyAlive(ParticleSystem[] systems)
    {
        foreach (ParticleSystem ps in systems)
        {
            if (ps != null && ps.IsAlive(false))
            {
                return true;
            }
        }
        return false;
    }
}
