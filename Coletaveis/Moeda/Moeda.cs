using UnityEngine;

public class Moeda : MonoBehaviour
{
    public int quantidade = 1; 

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Encontra o GameManager na cena (se não estiver ligado no Inspector)
            GameManager gm = FindAnyObjectByType<GameManager>();

            if (gm != null)
            {
                gm.AddPoints(quantidade); // Chama a função para somar pontos e atualizar a UI
            }

            Destroy(gameObject);
        }
    }
}