using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }    // Singleton instanca GameManager skripte

    public BoardManager board;
    public GameObject uiCanvas;

    private int level = 0;    // Tekući nivo
    private int numberOfLevels;    // Broj nivoa
    private int levelReached;    // Maksimalno dosegnuti nivo
    private int remainingFields;    // Broj preostalih polja
    private float cellSize;    // Veličina ćelije
    private bool solved;
    private GameObject gameOverScreen;    // Referenca ka Game Over ekranu
    private GameObject levelSelectionScreen;    // Referenca ka Level Selection ekranu

    public void LevelEnded(bool successfull)    // Metoda kojom se signaizira kraj nivoa
    {
        solved = successfull;
        gameOverScreen.transform.Find("DialogBox/Title").GetComponent<TMP_Text>().text = successfull ? "Great!" : "Ooops!";    // Ispiši odgovarajući naslov okvira
        gameOverScreen.transform.Find("DialogBox/ButtonPlay").GetComponent<Button>().interactable = !successfull || level < numberOfLevels - 1;    // Isključi dugme ako nema više nivoa
        gameOverScreen.transform.Find("DialogBox/ButtonPlay/Text").GetComponent<TMP_Text>().text = successfull ? "Next level" : "Restart level";    // Ispiši odgovarajući naslov dugmeta
        gameOverScreen.SetActive(true);    // Prikaži Game Over UI

        if (successfull && level >= levelReached)    // Da li je uspješno doesgnut novi nivo
        {
            levelReached = level + 1;    // Postavi maksimalno dosegnuti nivo
            PlayerPrefs.SetInt("Level",  levelReached);    // Sačuvaj broj nivoa
            EnableLevelButtons(level);    // Podesi dostupnost dugmadi za izbor nivoa
        }
    }

    public void PlayButtonPressed()
    {
        if (solved)    // Da li je nivo uspješno riješen?
        {
            level++;    // Sljedeći nivo
        }
        remainingFields = board.Init(level);    // Inicijalizuj nivo
        gameOverScreen.SetActive(false);    // Sakrij Game Over UI
    }

    public void SelectLevel(int levelNumber)
    {
        level = levelNumber - 1;    // Umanji broj za 1 (zero based)
        remainingFields = board.Init(level);    // Inicijalizuj nivo
        levelSelectionScreen.SetActive(false);    // Sakrij UI za izbor nivoa
    }

    public void ShowLevelSelection()
    {
        gameOverScreen.SetActive(false);    // Sakrij Game Over UI
        levelSelectionScreen.SetActive(true);    // Prikazi Level Selection UI
    }

    void Awake()
    {
        // Singleton pattern GameManager skripte
        if (Instance != null)    // Ako već postoji instanca klase
        {
            Destroy(gameObject);    // Ne doyvoli novu instancu
            return;
        }

        Instance = this;    // Zapamti instancu klase

        numberOfLevels = Levels.fields.GetLength(0);

        cellSize = board.GetCellSize();    // Zatraži veličinu ćelije

        levelReached = PlayerPrefs.GetInt("Level", 0);    // Zatraži do kog nivoa je igrač do sada stigao
        level = levelReached;    // Postavi tekući nivo
        remainingFields = board.Init(level);    // Inicijalizuj nivo

        gameOverScreen = uiCanvas.transform.Find("GameOverScreen").gameObject;    // Prona]i Game Over UI
        levelSelectionScreen = uiCanvas.transform.Find("LevelSelectionScreen").gameObject;    // Pronađi Level Selection UI

        gameOverScreen.SetActive(false);    // Sakrij GameOver UI
        levelSelectionScreen.SetActive(false);    // Sakrij Level Selection UI

        EnableLevelButtons(level);    // Podesi dostupnost dugmadi za izbor nivoa
    }

    void Update()
    {
        if (Touchscreen.current?.primaryTouch.press.wasPressedThisFrame == true)    // Da li je dodirnut ekran?
        {
            Vector2 position = Touchscreen.current.primaryTouch.position.ReadValue();    // Očitaj koordinatu toucha
            Click(position);    // Obradi touch
        }
        else if (Mouse.current?.leftButton.wasPressedThisFrame == true)    // U suprotnom, da li je kliknut miš?
        {
            Vector2 position = Mouse.current.position.ReadValue();    // Očitaj koordinatu klika
            Click(position);    // Obradi klik
        }
    }

    void Click(Vector2 position)
    {
        if (!board.AcceptClicks())    // Ako  klikovi trenutno nijesu dozvoljeni ne nastavlja dalje
        {
            return;
        }

        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(position);    // Pretvori ekranske koordinate u stvarne

        var x = Mathf.FloorToInt(worldPosition.x / cellSize);    // Odredi kolonu u kojoj se nalazi ćelija
        var y = Mathf.FloorToInt(worldPosition.y / cellSize);    // Odredi vrstu u kojoj se nalazi ćelija

        if (board.IsCellAvailable(x, y))    // Da li se na datu ćeliju može skočiti?
        {
            board.JumpTo(x, y);    // Iniciraj skok na datu ćeliju
        }
    }

    void EnableLevelButtons(int level)
    {
        for (int i = 0; i < numberOfLevels; i++)
        {
            levelSelectionScreen.transform.Find("DialogBox/Grid/Level " + (i + 1)).GetComponent<Button>().interactable = i <= levelReached;    // Isključi dugmad za nivoe do kojih se nije došlo
        }
    }

}
