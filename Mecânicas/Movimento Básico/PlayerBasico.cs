using UnityEngine;

public class PlayerBasico : MonoBehaviour
{
    public Animator animator; 
    // Velocidade horizontal do jogador
    public float velocidade = 5f;

    // Força aplicada ao pular
    public float forcaPulo = 8f;

    // ************* VARIÁVEIS DE CHECAGEM DE CHÃO INUTILIZADAS *************
    // NÃO AS ESTAMOS USANDO PARA O PULO, MAS MANTEMOS AQUI
    public Transform checarChao;
    public float raioChecagem = 0.2f;
    public LayerMask chaoLayer;

    // Componentes
    private Rigidbody2D rb;
    private bool estaNoChao; // Mantemos para a animação (IsGrounded)

    void Start()
    {
        // Pega a referência ao Rigidbody2D do jogador
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Captura o movimento horizontal (setas ou A/D)
        float movimento = Input.GetAxisRaw("Horizontal");

        // **************** CORREÇÃO DE VELOCIDADE ****************
        // Usa 'velocity' (propriedade correta) em vez de 'linearVelocity' (depreciada)
        rb.linearVelocity = new Vector2(movimento * velocidade, rb.linearVelocity.y);

        // **************** PULO NO AR (AGORA NÃO PRECISA ESTAR NO CHÃO) ****************
        // Removemos a verificação '&& estaNoChao'
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            // Aplica a força do pulo, permitindo o pulo no ar (fds!)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
        }

        // Verifica se está tocando o chão (MANTIDO para animação IsGrounded)
        estaNoChao = Physics2D.OverlapCircle(checarChao.position, raioChecagem, chaoLayer);


        // Inverte o sprite quando muda de direção
        if (movimento != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(movimento), 1f, 1f);
        }

        // **************** LÓGICA DE ANIMAÇÃO ****************
        // A lógica da animação permanece a mesma, usando as checagens:

        bool isRunning = Mathf.Abs(movimento) > 0.01f;
        animator.SetBool("IsRunning", isRunning); 
        animator.SetBool("IsGrounded", estaNoChao);

        // Se você quiser uma animação de Pulo/Queda no ar,
        // adicione um código para SetTrigger("Jump") ou SetBool("IsFalling") aqui.
    }

    // Desenha o círculo de checagem do chão no editor (ajuda visualmente)
    void OnDrawGizmosSelected()
    {
        if (checarChao == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(checarChao.position, raioChecagem);
    }
}