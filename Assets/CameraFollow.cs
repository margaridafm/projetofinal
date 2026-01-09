using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform playerTarget; 
    
    // REMOVA o valor fixo aqui (ex: = new Vector3(0, 4, -10); )
    public Vector3 offset; 

    // NOVO: A função Start vai calcular o offset
    void Start()
    {
        // 1. Verificação de segurança
        if (playerTarget != null)
        {
            // O offset é a diferença entre a posição da câmara e a posição do jogador
            // Isto captura a sua posição e rotação manuais
            offset = transform.position - playerTarget.position;
        }
    }

    // A função LateUpdate permanece a mesma
    void LateUpdate()
    {
        if (playerTarget == null) return;

        // Nova Posição = Posição do Jogador + Offset (Calculado no Start)
        Vector3 newPosition = playerTarget.position + offset;
        transform.position = newPosition;

        // Opcional: Para garantir que a rotação se mantém
        // Se a câmara está a rodar, isto pode ser necessário:
        // transform.rotation = Quaternion.LookRotation(-offset.normalized);
    }
}