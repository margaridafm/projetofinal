using UnityEngine;
using UnityEngine.InputSystem;

public class moverjogador : MonoBehaviour
{
    public Rigidbody jogador;
    public float velocidade = 5f;

    [Header("Efeito Bebado")]
    public float rotationSpeed = 3f;
    public float maxAngle = 10f;

    void Start()
    {
        jogador = GetComponent<Rigidbody>();

        if (jogador == null)
        {
            Debug.LogError("Rigidbody está em falta no objeto. Movimento não funcionará!");
        }
    }

    void Update()
    {
        float horizontal = 0;
        float vertical = 0;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            horizontal = -1;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            horizontal = 1;
        }
        if (Keyboard.current.upArrowKey.isPressed)
        {
            vertical = 1;
        }
        if (Keyboard.current.downArrowKey.isPressed)
        {
            vertical = -1;
        }

        bool estaARenascer = false;

{
    if (jogador.position.y < -15f && !estaARenascer)
    {
        estaARenascer = true;

        float z = jogador.position.z;

        if (z < -90f)
            jogador.position = new Vector3(-1, 1f, -130f);
        else if (z < -40f)
            jogador.position = new Vector3(-1, 1f, -90f);
        else if (z < 11f)
            jogador.position = new Vector3(-1, 1f, -40f);
        else if (z < 65f)
            jogador.position = new Vector3(-1, 1f, 11f);
        else
            jogador.position = new Vector3(-1, 1f, 65f);

        // Garantir que fica em pé e para
        jogador.rotation = Quaternion.identity;
        Rigidbody rb = jogador.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    // Reset da flag quando já está em chão seguro
    if (jogador.position.y > 0f)
    {
        estaARenascer = false;
    }
}

        ApplyDrunkEffect();

        Vector3 movimento = new Vector3(horizontal, 0, vertical).normalized * velocidade * Time.deltaTime;

        if (jogador != null)
        {
            jogador.MovePosition(jogador.position + movimento);
        }
    }

    void ApplyDrunkEffect()
    {
        float angle = Mathf.Sin(Time.time * rotationSpeed) * maxAngle;

        Quaternion targetRotation = Quaternion.Euler(
            transform.localEulerAngles.x,
            transform.localEulerAngles.y,
            angle
        );

        transform.localRotation = targetRotation;
    }
}
