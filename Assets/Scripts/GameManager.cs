using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public BoardManager board;

    private int level = 0;    // Tekući nivo
    private int remainingFields;    // Broj preostalih polja
    private float cellSize;    // Veličina ćelije

    void Start()
    {
        cellSize = board.GetCellSize();    // Zatraži veličinu ćelije
        remainingFields = board.Init(level);    // Inicijalizuj nivo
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
}
