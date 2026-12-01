using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PortalMenuController : MonoBehaviour
{
    [Header("Dostępne zasoby (ScriptableObjects)")]
    [SerializeField] private List<CharacterClass> allClasses;
    [SerializeField] private List<WeaponData> allWeapons;
    [SerializeField] private List<SpellData> allSpells;

    [Header("Kontenery ScrollView (Content)")]
    [SerializeField] private Transform classContent;
    [SerializeField] private Transform weaponContent;
    [SerializeField] private Transform spellContent;

    [Header("Prefab")]
    [SerializeField] private GameObject slotPrefab;

    [SerializeField] private GameObject spellSlotPrefab;


    [Header("PlayerDetailsPanel UI")]
    [SerializeField] private Image imgWeapon;

    [SerializeField] private TMP_Text txtWeapon;
    [SerializeField] private Transform spellSlotsContainer;
    [SerializeField] private TextMeshProUGUI txtStats;

    [Header("Przyciski i Input System")]
    [SerializeField] private Button btnTeleport;
    [SerializeField] private Button btnExit;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private string gameplayActionMap = "Player";
    [SerializeField] private string uiActionMap = "UI";

    private CharacterClass selectedClass;
    private WeaponData selectedWeapon;
    private List<SpellData> selectedSpells = new List<SpellData>();

    private int activeSpellSlotIndex = -1;

    [SerializeField] private Player player;

    [SerializeField] private PlayerClassHandler playerClassHandler;

    public string DungeonName = "First_Dungeone";



    private void Awake()
    {
        if (btnExit != null) btnExit.onClick.AddListener(CloseMenu);
        if (btnTeleport != null) btnTeleport.onClick.AddListener(OnTeleportClicked);
    }

    private void OnEnable()
    {
        PauseGame();

        PopulateAllLists();
        SetDefaultSelection();
        UpdatePlayerDetailsUI();
    }

    private void OnDisable()
    {
        ResumeGame();
    }

    private void PopulateAllLists()
    {
        GameObject newUIItem = null;
        ClearContainer(classContent);
        ClearContainer(weaponContent);
        ClearContainer(spellContent);

        // Klasy
        foreach (var playerClass in allClasses)
        {
            if (playerClass.isUnlocked)
            {
                newUIItem = Instantiate(slotPrefab, classContent);
                // Załóżmy, że klasa ma pole className, icon
                SetupClassButton(newUIItem, playerClass, () => SelectClass(playerClass));
            }
        }

        // Bronie
        foreach (var weapon in allWeapons)
        {
            if (weapon.isUnlocked)
            {
                newUIItem = Instantiate(slotPrefab, weaponContent);
                // Załóżmy, że broń ma pole weaponName, icon
                SetupWeaponButton(newUIItem, weapon, () => SelectWeapon(weapon));
            }
        }

        // Spelle
        foreach (var spell in allSpells)
        {
            if (spell.isUnlocked) {
                newUIItem = Instantiate(slotPrefab, spellContent);
            SetupSpellButton(newUIItem, spell, () => AssignSpellToNextAvailableSlot(spell));
            }
        }
    }

    private void SetupWeaponButton(GameObject uiItem, WeaponData weapon, Action onClickAction)
    {
        TMP_Text nameText = uiItem.transform.Find("NameText")?.GetComponent<TMP_Text>();
        if (nameText) nameText.text = weapon.weaponName;

        Image iconImage = uiItem.transform.Find("Icon")?.GetComponent<Image>();
        if (iconImage) iconImage.sprite = weapon.weaponIcon;

        Button btn = uiItem.GetComponent<Button>();
        if (btn != null)
        {
            // Kliknięcie myszką / zatwierdzenie padem wybiera ten przedmiot do panelu szczegółów
            
            
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => onClickAction?.Invoke());
            

        }

        // Obsługa fokusu dla pada (gdy gracz najeżdża padem na kafelek, automatycznie pokazuj jego statysty!)
        EventTrigger trigger = uiItem.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.Select;
        //entry.callback.AddListener((eventData) => { DisplayWeaponDetails(weapon); });
        trigger.triggers.Add(entry);
    }

    private void SetupClassButton(GameObject uiItem, CharacterClass characterClass, Action onClickAction)
    {
        TMP_Text nameText = uiItem.transform.Find("NameText")?.GetComponent<TMP_Text>();
        if (nameText) nameText.text = characterClass.className;

        Image iconImage = uiItem.transform.Find("Icon")?.GetComponent<Image>();
        if (iconImage) iconImage.sprite = characterClass.icon;

        Button btn = uiItem.GetComponent<Button>();
        if (btn != null)
        {
            // Kliknięcie myszką / zatwierdzenie padem wybiera ten przedmiot do panelu szczegółów


            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => onClickAction?.Invoke());


        }

        // Obsługa fokusu dla pada (gdy gracz najeżdża padem na kafelek, automatycznie pokazuj jego statysty!)
        EventTrigger trigger = uiItem.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.Select;
        //entry.callback.AddListener((eventData) => { DisplayClassDetails(characterClass); });
        trigger.triggers.Add(entry);
    }

    private void SetupSpellButton(GameObject uiItem, SpellData spell,Action onClickAction)
    {
        TMP_Text nameText = uiItem.transform.Find("NameText")?.GetComponent<TMP_Text>();
        if (nameText) nameText.text = spell.spellName;

        Image iconImage = uiItem.transform.Find("Icon")?.GetComponent<Image>();
        if (iconImage) iconImage.sprite = spell.spellIcon;

        Button btn = uiItem.GetComponent<Button>();
        if (btn != null)
        {


            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => onClickAction?.Invoke());


        }

        // Obsługa fokusu dla pada (gdy gracz najeżdża padem na kafelek, automatycznie pokazuj jego statysty!)
        EventTrigger trigger = uiItem.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.Select;
        //entry.callback.AddListener((eventData) => { DisplayWeaponDetails(weapon); });
        trigger.triggers.Add(entry);
    }
    private void SetDefaultSelection()
    {
        if (selectedClass == null && allClasses.Count > 0)
            SelectClass(allClasses[0]);

        if (selectedWeapon == null && allWeapons.Count > 0)
            SelectWeapon(allWeapons[0]);

        
    }

    private void SelectClass(CharacterClass newClass)
    {
        selectedClass = newClass;

        selectedSpells.Clear();
        for (int i = 0; i < newClass.maxSpellSlots; i++)
        {
            if (i < allSpells.Count)
                selectedSpells.Add(allSpells[i]);
            else
                selectedSpells.Add(null);
        }
        activeSpellSlotIndex = 0;
        RebuildSpellSlotsUI();
        playerClassHandler.InitializeClass(newClass);
        UpdatePlayerDetailsUI();
    }

    private void SelectWeapon(WeaponData newWeapon)
    {
        selectedWeapon = newWeapon;
        if (imgWeapon != null) imgWeapon.sprite = newWeapon.weaponIcon;
        if (txtWeapon != null) txtWeapon.text = newWeapon.weaponName;
        playerClassHandler.EquipWeapon(newWeapon);
        UpdatePlayerDetailsUI();
    }

    private void SelectSpellSlotToEdit(int index)
    {
        activeSpellSlotIndex = index;
        Debug.Log($"Wybrano slot spella nr: {index + 1} do zmiany.");
    }

    private void AssignSpellToNextAvailableSlot(SpellData newSpell)
    {
       if(activeSpellSlotIndex>=0 && activeSpellSlotIndex < selectedSpells.Count)
        {
            selectedSpells[activeSpellSlotIndex] = newSpell;
            RebuildSpellSlotsUI();
            UpdatePlayerDetailsUI();
        }
    }

    // Dynamiczne budowanie slotów w panelu gracza zależnie od klasy
    private void RebuildSpellSlotsUI()
    {
        if (spellSlotsContainer == null || slotPrefab == null) return;

        foreach (Transform child in spellSlotsContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < selectedClass.maxSpellSlots; i++)
        {
            GameObject slotObj = Instantiate(spellSlotPrefab, spellSlotsContainer);

            
            // Pobieramy referencje z utworzonego slotu spella
            Image iconImage = slotObj.transform.Find("Icon")?.GetComponent<Image>();
            if (iconImage == null) iconImage = slotObj.GetComponent<Image>();

            TextMeshProUGUI nameTxt = slotObj.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();

            // Przypisanie danych do slotu
            if (i < selectedSpells.Count && selectedSpells[i] != null)
            {
                if (iconImage != null) { iconImage.gameObject.SetActive(true); iconImage.sprite = selectedSpells[i].spellIcon; }
                if (nameTxt != null) nameTxt.text = selectedSpells[i].spellName;
                playerClassHandler.EquipSpell(selectedSpells[i], i);
            }
            else
            {
                if (iconImage != null) iconImage.gameObject.SetActive(false);
                if (nameTxt != null) nameTxt.text = "Pusty";
            }

            // Obsługa kliknięcia w slot, aby uaktywnić go do edycji
            int slotIndex = i; // Lokalna kopia do lambdy
            Button slotButton = slotObj.GetComponent<Button>();
            if (slotButton != null)
            {
                slotButton.onClick.AddListener(() => SelectSpellSlotToEdit(slotIndex));
            }
            
            EventTrigger trigger = slotObj.GetComponent<EventTrigger>();
            if(trigger == null)
            {
                trigger = slotObj.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry rightClickEntry = new EventTrigger.Entry();
            rightClickEntry.eventID = EventTriggerType.PointerClick;
            rightClickEntry.callback.AddListener((data) =>
            {
                PointerEventData pointerData = (PointerEventData)data;
                if (pointerData.button == PointerEventData.InputButton.Right)
                {
                    RemoveSpellFromSlot(slotIndex);

                }
            });
            trigger.triggers.Add(rightClickEntry);
            
        }
    }

    private void RemoveSpellFromSlot(int index)
    {
        if(index>=0 && index < selectedSpells.Count)
        {
            selectedSpells[index] = null;
            playerClassHandler.EquipSpell(null, index);
            RebuildSpellSlotsUI();
            UpdatePlayerDetailsUI();
            Debug.Log($"Usunięto spell ze slotu nr: {index + 1}");
        }
    }

    private void UpdatePlayerDetailsUI()
    {
        if (txtStats == null) return;

        string className = selectedClass != null ? selectedClass.name : "Brak";
        float HP = selectedClass != null ? player.MaxHp : 0;
        float DMG = selectedClass != null ? player.Dmg : 0;
        float attackSpeed = selectedClass != null ? player.AttackSpeed : 0;
        float DEF = selectedClass != null ? player.Def : 0;
        float speed = selectedClass != null ? player.Speed : 0;

        Debug.Log(HP);

        txtStats.text = $"Klasa: {className}\n" +
                        $"Punkty życia: {HP}\n" +
                        $"Obrażenia:{DMG}\n"+
                        $"Prędkość ataku:{attackSpeed}\n" +
                        $"Obrona:{DEF}\n" +
                        $"Szybkość:{speed}\n";
    }

    private void OnTeleportClicked()
    {
        
        Debug.Log("Przeniesienie do sceny z lochem!");
        SceneManager.LoadScene(DungeonName);
    }

    public void CloseMenu()
    {
        gameObject.SetActive(false);
    }

    private void ClearContainer(Transform container)
    {
        if (container == null) return;
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }

    public void PauseGame()
    {
        
        
        Time.timeScale = 0f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        playerInput.SwitchCurrentActionMap("UI");
        
    }

    public void ResumeGame()
    {
        
        Time.timeScale = 1f;

        Cursor.visible = false;

        playerInput.SwitchCurrentActionMap("Player");
        EventSystem.current.SetSelectedGameObject(null);
    }
}
