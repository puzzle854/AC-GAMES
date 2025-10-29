using UnityEngine;
using TMPro; // NECESSÁRIO para TextMeshPro

public class GameManager : MonoBehaviour
{
    // === VARIÁVEIS DE PONTUAÇÃO E UI ===
    [Header("Pontuação do jogador")]
    public int score = 0; 
    
    // Referência à sua UI: arraste o Text_Points (1) aqui no Inspector.
    public TextMeshProUGUI scoreText; 

    // === INICIALIZAÇÃO ===
    void Start()
    {
        // Garante que o score comece em 0 e atualiza a UI
        score = 0;
        UpdateScoreDisplay();
    }

    // === FUNÇÕES PÚBLICAS PARA COLETÁVEIS ===

    // Função chamada para somar pontos
    public void AddPoints(int amount)
    {
        score += amount;
        UpdateScoreDisplay(); // Atualiza a UI imediatamente
        Debug.Log($"Score atualizado: {score}");
    }

    // Método público para resetar a pontuação
    public void ResetarScore()
    {
        score = 0;
        UpdateScoreDisplay(); // Atualiza a UI imediatamente
        Debug.Log("Score resetado.");
    }
    
    // === FUNÇÃO INTERNA DA UI ===

    // Função para atualizar o texto na tela
    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Pontos: " + score.ToString();
        }
    }
}