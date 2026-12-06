using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class BoardManager : MonoBehaviour
{
    public int width;    // Broj polja po širini
    public int height;    // Broj polja po visini
    public AnimatedTile waterTile;    // Referenca ka animiranom sprajtu vode
    public FrogController frog;    // Referenca ka FrogController skripti
    public GameObject icePrefab;    // Referenca ka prefabu leda
    public GameObject stars;    // Referenca ka objektu sa česticama zvijezda
    public float displayDelay = 0.1f;    // Vrijeme između pojavljivanja dva ledena polja
	public float jumpDuration = 0.5f;    // Trajanje skoka

    private Tilemap tilemap;    // Referenca ka tilemapi
    private Grid grid;    // Referenca ka gridu tilemape

    private int level = 0;    // Broj trenutnog nivoa
    private IceController[,] iceFields;    // Reference ka kontrolerima svakog polja leda na tabli
    private Vector2Int frogPosition;    // Polje na kom žaba trenutno stoji

    private bool initialized = true;    // Da li je završena inicijalizacija
    private float time = 0f;    // Proteklo vrijeme
    private int numberOfFields;    // Ukupan broj polja
    private int remainingFields;    // Preostali broj polja
    private int currentField = 0;    // Redni broj polja koje se trenutno prikazuje
    List<Vector2Int> icePositions;    // Pozicije ledenih polja
    private int[] fieldOrder;    // Redosljed pojavljivanja polja

    private bool jumping = false;    // Da li je skok u toku?
    private Vector2 jumpStart;    // Početna pozicija skoka
    private Vector2 jumpEnd;    // Krajnja pozicija skoka

    public bool AcceptClicks()    // Metoda koja vraća da li se prihvataju klikovi
    {
        return initialized && !jumping;
    }

    public Vector3 CellToWorld(Vector2Int cellIndex)    // Metoda koja vraća poziciju sredine polja na osnovu broja njegove vrste i kolone
    {
        return grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public float GetCellSize()    // Metoda koja vraća širinu ćelije
    {
        return grid.cellSize.x;    // rati širinu ćelije
    }

    public bool IsCellAvailable(int x, int y)    // Metoda koja vraća da li je polje slobodno za skok na njega
    {
        return x >= 0 && y >= 0 && x < width && y < height && iceFields[x, y].IsAvailable();
    }

    public void JumpTo(int x, int y)  // Metoda koja inicira skok na dato polje
    {
        remainingFields--;    // Umanji broj preostalih polja

        if (x > frogPosition.x)    // Ako se skače nadesno
        {
            frog.gameObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);    // Zarotiraj žabu za 180 stepeni oko y-ose
        }
        else
        {
            frog.gameObject.transform.rotation = Quaternion.identity;    // Vrati žabu u originalni položaj
        }

        ShowAvailableFields(frogPosition, false);    // Označi polja na koje je moguće skočiti
        iceFields[frogPosition.x, frogPosition.y].Hide();    // Sakrij polje na kome je bila žaba

        frogPosition = new Vector2Int(x, y);    // Zapamti novu poziciju žabe
        frog.Jump();    // Animacija i zvuk skoka


        jumpStart = frog.gameObject.transform.position;    // Zapamti sa koje koordinate se skače
        jumpEnd = CellToWorld(new Vector2Int(x, y));    // Koordinata doskoka

        time = 0f;    // Inicijaliyuj vrijeme
        jumping = true;    // Označi početak skoka
    }

    void Awake()
    {
        tilemap = GetComponentInChildren<Tilemap>();    // Preuzimanje Tilemap komponente iz "djeteta" komponente
        grid = GetComponent<Grid>();    // Preuzimanje Grid komponente

        iceFields = new IceController[width, height];    // Kreiranje dvodimenzionalnog niza odgovarajuće veličine

        for (int y = 0; y < height; y++)    // Prolazak kroz sve vrste
        {
            for (int x = 0; x < height; x++)    // Prolazak kroz sve kolona
            {
                tilemap.SetTile(new Vector3Int(x, y, 0), waterTile);    // Dodijeli sprajt vode polju na koordinati (x, y)
                GameObject ice = Instantiate(icePrefab, CellToWorld(new Vector2Int(x, y)), Quaternion.identity);    // Kreiranje nove instance leda na osnovu prefaba
                iceFields[x, y] = ice.GetComponent<IceController>();    // Preuzmi referencu ka controller skripti datog polja
            }
        }
    }

    public int Init(int levelNumber)    // Inicijalizacija nivoa
    {
        level = levelNumber;    // Zapamti trenutni broj nivoa

        frog.gameObject.SetActive(false);    // Sakrij žabu

        for (int y = 0; y < height; y++)    // Prolazak kroz sve vrste
        {
            for (int x = 0; x < height; x++)    // Prolazak kroz sve kolona
            {
                iceFields[x, y].Hide();    // Sakrij polje
            }
        }

        GetLevelData(level);

        remainingFields = numberOfFields - 1;    // Broj preostalih polja je jednak broju polja umanjenim za 1

        fieldOrder = new int[numberOfFields];    // Inicijalizuj niz redosljeda prikazivanja polja
        for (int i = 0; i < numberOfFields; i++)    // Kreiraj rastući niz vrijednosti od 0 do broj polja - 1
        {
            fieldOrder[i] = i;
        }

        for (int i = 0; i < numberOfFields; i++)    // Randomizuj redosljed vrijednosti prolaskom kroz sva polja
        {
			int j = Random.Range(0, numberOfFields);    // Izaberi slučajno polje
            if (i != j)    // Ukoliko je slučajno izabrano polje drugačije od trenutnog zamijeni im vrijednosti
            {
                (fieldOrder[i], fieldOrder[j]) = (fieldOrder[j], fieldOrder[i]);
            }
        }

        time = 0f;    // Resetuj tajmer
        currentField = 0;    // Resetuj početno polje
        initialized = false;    // Zahtijevaj inicijalizaciju

        return numberOfFields;    // Vrati broj raspoloživih polja
    }

    void Update()
    {
        if (jumping) {    // Da li je skok u toku?
            time += Time.deltaTime;    // Uvećaj tajmer za proteklo vrijeme
            if (time >= jumpDuration)    // Da li je isteklo zadato vrijeme skoka
            {
                frog.gameObject.transform.position = jumpEnd;    // Pozicioniraj žabu na ciljnu koordinatu
                var available = ShowAvailableFields(frogPosition, true);    // Prikaži raspoloživa polja
                jumping = false;    // Proglasi skakanje završenim

                if (remainingFields == 0)    // Ako nije preostalo nijedno polje
                {
                    GameManager.Instance.LevelEnded(true);    // Signaliziraj uspješan zavrpšetak
                }
                else if (available == 0)    // U suprotnom, ako nema raspoloživih polja
                {
                    GameManager.Instance.LevelEnded(false);    // Signaliziraj neuspješan zavrpšetak
                }

                return;    // Ne nastavljaj dalje
            }

            var pos = new Vector2(    // Izračunaj novu poziciju žabe
  			  jumpStart.x + (jumpEnd.x - jumpStart.x) * time / jumpDuration,
  			  jumpStart.y + (jumpEnd.y - jumpStart.y) * time / jumpDuration * (1f + Mathf.Sign(jumpEnd.y - jumpStart.y) * Mathf.Sin(time / jumpDuration * Mathf.PI)));

            frog.gameObject.transform.position = pos;    // Pomjeri žabu na novu poziciju
            return;    // Ne nastavljaj dalje
        }

        if (initialized)    // Ako je inicijalizacija završena ne nastavljaj dalje
        {
            return;
        }

        time += Time.deltaTime;    // Uvećaj vrijeme za proteklo vrijeme
        if (time < displayDelay)    // Ako je proteklo manje vremena od definisanog ne nastavljaj dalje
        {
            return;
        }

        if (currentField >= numberOfFields)
        {
            frog.Spawn(this, frogPosition);    // Pozicioniraj žabu na datu poziciju
            frog.gameObject.SetActive(true);    // Prikaži žabu
            ShowAvailableFields(frogPosition, true);    // Označi polja na koje je moguće skočiti
            initialized = true;    // Inicijalizacija je završena
            return;    // Ne nastavljaj dalje
        }

        var position = icePositions[fieldOrder[currentField]];    // Preuzmi poziciju tekućeg polja po slučajnom redosljedu
        iceFields[position.x, position.y].Show();    // Prikaži polje na datoj poziciji

        time -= displayDelay;    // Umanji proteklo vrijeme za sljedeće polje
        currentField++;    // Pređi na sljedeće polje
    }

    int ShowAvailableFields(Vector2Int frogPosition, bool available)    // Metoda koja označava i prebrojava polja na koja je moguće skočiti
    {
        int marked = 0;    // Broj raspoloživih polja

        for (int y = 0; y < height; y++)    // Prolazak kroz sve vrste
        {
            for (int x = 0; x < height; x++)    // Prolazak kroz sve kolone
            {
                if (!iceFields[x, y].IsVisible())    // Ako polje nije vidljivo ignoriši ga
                {
                    continue;
                }

                int dx = Mathf.Abs(frogPosition.x - x);    // Odredi rastojanje polja po x-osi
                int dy = Mathf.Abs(frogPosition.y - y);    // Odredi rastojanje polja po y-osi

                iceFields[x, y].SetAvailable(available && dx * dy == 2);    // Označi polja u zavisnosti od toga da li predstavljaju "konjićev skok"

                if (iceFields[x, y].IsAvailable())    // Ako je polje raspoloživo
                {
                    marked++;    // Uvećaj broj raspoloživih polja

                    if (remainingFields == 1)    // Ako je preostalo samo jedno polje
                    {
                        stars.transform.position = CellToWorld(new Vector2Int(x, y));    // Postavi zvijezde na dato polje
                        stars.SetActive(true);    // Aktiviraj čestice zvijezda
                    }
                }

                if (remainingFields == 0)    // Ako više nema preostalih polja
                {
                    stars.SetActive(false);    // Deaktiviraj čestice zvijezda
                }
            }
        }

        return marked;    // Vrati broj raspoloživih polja
    }

    void GetLevelData(int level)
    {
        numberOfFields = 0;
        icePositions = new List<Vector2Int>();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var f = Levels.fields[level, height - 1 - y][x];
                if (f == '.')
                {
                    continue;
                }

                if (f == 'F')
                {
                    frogPosition = new Vector2Int(x, y);
                }

                numberOfFields++;
                icePositions.Add(new Vector2Int(x, y));
            }
        }
    }
}
