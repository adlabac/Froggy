using UnityEngine;

public class FrogController : MonoBehaviour
{
    private BoardManager board;    // Referenca ka BoardManager skripti
    private Animator animator;    // Referenca ka Animator komponenti
    private Vector2Int cell;    // Vrsta i kolona polja na kom se nalazi žaba
    private AudioSource audioSource;    // Referenca ka AudioSource komponenti

    void Start()
    {
        animator = GetComponent<Animator>();    // Preuzmi Animator komponentu
        audioSource = GetComponent<AudioSource>();    // Preuzimanje AudioSource komponente
    }

    public void Spawn(BoardManager boardManager, Vector2Int cellPosition)    // Metoda koja pozicionira žabu na dato polje
    {
        board = boardManager;    // Preuzimanje reference ka BoardManager skripti
        cell = cellPosition;    // Preuzimanje koordinate polja

        transform.position = board.CellToWorld(cell);    // Pozicioniraj žaabu na sredinu traženog polja
    }

    public void Jump()    // Metoda kojom se pokreću animacija i zvuk skoka
    {
        animator.SetTrigger("Jump");    // Aktiviraj trigger animacije skoka
        audioSource.Play();    // Pokreni zvuk skoka
    }
}
