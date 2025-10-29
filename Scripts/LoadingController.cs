using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video; // Para controlar o componente de vídeo
using System.Collections;

public class LoadingController : MonoBehaviour
{
    // Arraste seu componente VideoPlayer aqui no Inspector
    public VideoPlayer videoPlayer; 
    
    // Nome da cena principal do jogo a ser carregada (ex: "Level_1")
private const string MainGameSceneName = "GameLevel1"; // EX: O nome da sua primeira fase    
    void Start()
    {
        // Garante que o vídeo está configurado e começa a tocar
        if (videoPlayer != null)
        {
            videoPlayer.Play();
            
            // Subscreve ao evento que dispara quando o vídeo termina
            videoPlayer.loopPointReached += OnVideoFinished;
        }
        
        // **OPCIONAL:** Se você não usa um vídeo, use:
        // StartCoroutine(LoadAsyncGame(2f)); // Espera 2 segundos antes de carregar o jogo
    }
    
    // Chama o carregamento assíncrono quando o vídeo termina
    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Vídeo de carregamento terminado. Iniciando carregamento do jogo.");
        StartCoroutine(LoadAsyncGame(0f)); // Começa a carregar imediatamente
    }

    // Coroutine para carregar a cena do jogo em segundo plano
    IEnumerator LoadAsyncGame(float delay)
    {
        // Espera pelo tempo de delay (se o vídeo não for usado)
        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }
        
        // Inicia o carregamento da cena principal do jogo
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(MainGameSceneName);

        // Enquanto a cena não estiver 100% carregada
        while (!asyncLoad.isDone)
        {
            // Você pode atualizar uma barra de progresso aqui usando asyncLoad.progress
            // Debug.Log($"Progresso: {asyncLoad.progress * 100}%");
            yield return null;
        }
    }
}