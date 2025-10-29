using UnityEngine;
using UnityEngine.SceneManagement; // Importação essencial para carregar cenas

public class MenuController : MonoBehaviour
{
    // Nome da sua cena de jogo ou da cena de carregamento.
    // Você pode mudar o nome "GameLevel" para o nome real da sua próxima cena.
    private const string GameSceneName = "GameLevel"; 
    
    // Método chamado pelo botão "NEW GAME"
    public void StartNewGame()
    {
        Debug.Log("Iniciando Novo Jogo...");
        
        // Carrega a cena do jogo (ou a cena de Loading)
        SceneManager.LoadScene(GameSceneName);
    }

    // Método chamado pelo botão "CONTINUE"
    public void ContinueGame()
    {
        Debug.Log("Continuando Jogo...");
        
        // Por enquanto, faz a mesma coisa, mas você pode adicionar lógica de Save/Load aqui no futuro.
        SceneManager.LoadScene(GameSceneName);
    }
    
    // Método opcional para o botão "QUIT"
    public void QuitGame()
    {
        Debug.Log("Saindo do Jogo...");
        
        // Se estiver no editor do Unity, não fará nada.
        Application.Quit();
        
        // Se for um jogo compilado, ele fecha o aplicativo.
    }
}