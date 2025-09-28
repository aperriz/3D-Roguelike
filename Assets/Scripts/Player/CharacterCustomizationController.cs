using System.Collections.Generic;
using Mirror;
using TMPro;
using UnityEngine;
using Player;
using PlayerClassEnum = Player.PlayerEnums.PlayerClassEnum;
using PlayerSexEnum = Player.PlayerEnums.PlayerSexEnum;
using System.Linq;
using Unity.VisualScripting;

public class CharacterCustomizationController : NetworkBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] Transform characterTransform;

    [Header("Character Style")]
    [SerializeField] List<Material> styles = new();
    [SyncVar][SerializeField][ReadOnly] int currentTexture = 0;
    [SyncVar(hook = nameof(OnArmorSetChanged))][SerializeField][ReadOnly] string currentArmorSet;

    [Header("Character Class")]
    [SerializeField] List<PlayerClassEnum> classes = new();
    [SyncVar][SerializeField][ReadOnly] int currentClass = 0;
    [SerializeField] Avatar humanAvatar;

    [Header("Character Gender")]
    [SyncVar][SerializeField][ReadOnly] byte currentGender = 0;

    [Header("Character Armor")]
    [SerializeField] ArmorSet mageArmor;
    [SerializeField] ArmorSet warriorArmor;
    [SerializeField] ArmorSet paladinArmor;
    [SerializeField] ArmorSet clericArmor;
    [SerializeField] ArmorSet rogueArmor;

    [Header("UI")]
    [SerializeField] GameObject uiObject;
    [SerializeField] TMP_Text styleText;
    [SerializeField] TMP_Text classText;
    [SerializeField] TMP_Text genderText;

    [Header("Camera")]
    [SerializeField] public GameObject fpvCam;
    [SerializeField] GameObject menuCam;

    [HideInInspector]
    private CharacterObjectGroups male = new();

    [HideInInspector]
    private CharacterObjectGroups female = new();

    [HideInInspector]
    private CharacterObjectListsAllGender allGender = new();

    private HashSet<GameObject> enabledObjects = new();

    private Dictionary<string, ArmorSet> armorSetLookUp = new();

    public bool MenuOpen
    {
        get
        {
            bool menuActive = menuCam != null && menuCam && menuCam.activeSelf;
            bool uiActive = uiObject != null && uiObject && uiObject.activeSelf;
            return menuActive || uiActive;
        }
        set
        {
            if (menuCam != null && menuCam)
                menuCam.SetActive(value);
            if (uiObject != null && uiObject)
                uiObject.SetActive(value);
        }
    }

    private void Awake()
    {
        armorSetLookUp = new Dictionary<string, ArmorSet>
        {
            { "Mage", mageArmor },
            { "Warrior", warriorArmor },
            { "Paladin", paladinArmor },
            { "Cleric", clericArmor },
            { "Rogue", rogueArmor }
        };
    }

    private void Start()
    {
        if (!isServer)
        {
            return;
        }

        RpcBuildLists();
        SetArmorSet("Mage");
        SetTexture(currentTexture);

    }

    private void Update()
    {
        if (!isLocalPlayer)
        {
            if (fpvCam != null)
            {
                Destroy(fpvCam);
            }
            if (menuCam != null)
            {
                Destroy(menuCam);
            }

            if (uiObject != null)
            {
                Destroy(uiObject);
            }

            return;
        }
    }

    public void NextTexture()
    {
        currentTexture++;
        if (currentTexture >= styles.Count)
        {
            currentTexture = 0;
        }

        SetTexture(currentTexture);
    }

    public void PreviousTexture()
    {
        currentTexture--;
        if (currentTexture < 0)
        {
            currentTexture = styles.Count - 1;
        }

        SetTexture(currentTexture);
    }

    private void SetTexture(int index)
    {
        if (!isServer)
        {
            CmdSetTexture(index);
            return;
        }

        RpcSetTexture(index);
    }

    public void NextClass()
    {
        currentClass++;
        if (currentClass >= classes.Count)
        {
            currentClass = 0;
        }

        SetClass(currentClass);
    }

    public void PreviousClass()
    {
        currentClass--;
        if (currentClass < 0)
        {
            currentClass = classes.Count - 1;
        }

        SetClass(currentClass);
    }

    private void SetClass(int index)
    {
        if (!isServer)
        {
            CmdSetClass(index);
            return;
        }

        currentClass = index;
        playerController.SetPlayerClass(classes[index]);

        RpcUpdateClassText();

        //Debug.Log("[CC] Setting class to " + classes[index].ToString());

        switch (classes[index])
        {
            case PlayerClassEnum.MAGE:
                Debug.Log("[CC] Setting class to MAGE");
                SetArmorSet(FindArmorSetName(mageArmor));
                break;
            case PlayerClassEnum.WARRIOR:
                Debug.Log("[CC] Setting class to WARRIOR");
                SetArmorSet(FindArmorSetName(warriorArmor));
                break;
            case PlayerClassEnum.ROGUE:
                Debug.Log("[CC] Setting class to ROGUE");
                SetArmorSet(FindArmorSetName(rogueArmor));
                break;
            case PlayerClassEnum.CLERIC:
                Debug.Log("[CC] Setting class to CLERIC");
                SetArmorSet(FindArmorSetName(clericArmor));
                break;
            case PlayerClassEnum.PALADIN:
                Debug.Log("[CC] Setting class to PALADIN");
                SetArmorSet(FindArmorSetName(paladinArmor));
                break;
        }

    }

    public void SwitchGender()
    {

        if (!isServer)
        {
            CmdSwitchGender();
            return;
        }

        if ((PlayerSexEnum)currentGender == PlayerSexEnum.MALE)
        {
            currentGender = (byte)PlayerSexEnum.FEMALE;
            
            SetClass(currentClass);
        }
        else
        {
            currentGender = (byte)PlayerSexEnum.MALE;
            
            SetClass(currentClass);
        }

        RpcUpdateGenderText();
    }

    private void EnableArmorSet(ArmorSet armorSet)
    {

        if (armorSet == null)
        {
            Debug.LogError("[CC] Armor set is null");
            return;
        }

        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.headAllElementsName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.headNoElementsName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.eyebrowName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.facialHairName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.torsoName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.arm_Upper_RightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.arm_Upper_LeftName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.arm_Lower_RightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.arm_Lower_LeftName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.hand_RightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.hand_LeftName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.hipsName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.leg_RightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.leg_LeftName));

        //All gender
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.headCoveringName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.hairName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.headAttatchmentName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.chestAttatchmentName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.backAttatchmentName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.sholderAttatchementRightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.sholderAttatchementLeftName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.elbowAttachmentRightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.elbowAttachmentLeftName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.hipsAttatchmentName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.kneeAttachmentRightName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.kneeAttachmentLeftName));
        EnableObject(FindObjectInChildrenRecusively(characterTransform, armorSet.extraAttachmentName));

    }

    private void DisableArmorSet()
    {
        if (enabledObjects == null || enabledObjects.Count == 0)
        {
            return;
        }
        foreach (GameObject g in enabledObjects.ToList())
        {
            DisableObject(g);
        }
    }

    private GameObject FindObjectInChildrenRecusively(Transform parent, string name)
    {
        if (name == null || parent == null)
        {
            return null;
        }

        GameObject go = null;

        string gender = (PlayerSexEnum)currentGender == PlayerSexEnum.FEMALE ? "Female" : "Male";

        string updatedName = name.Replace("_Male", $"_{gender}");

        //Debug.Log($"[CC] Looking for {updatedName} in {parent.name}");

        foreach (Transform child in parent)
        {
            if (child.name == updatedName)
            {
                return child.gameObject;
            }

            go = FindObjectInChildrenRecusively(child, updatedName);

            if (go != null)
            {
                return go;
            }
        }

        //Debug.LogError($"[CC] Could not find {updatedName} in {parent.name}");

        return null;
    }

    private void EnableObject(GameObject g)
    {
        if (g == null)
        {
            //Debug.LogError("[CC] GameObject is null");
            return;
        }
        g.SetActive(true);
        enabledObjects.Add(g);
    }

    private void DisableObject(GameObject g)
    {
        if (g == null)
        {
            return;
        }
        g.SetActive(false);
        enabledObjects.Remove(g);
    }

    public void ConfirmSettings()
    {
        fpvCam.SetActive(true);
        menuCam.SetActive(false);
        uiObject.SetActive(false);
        playerController.CmdEnableComponents();
        GameManager.instance.playersWhoHaveCharacter.Value++;
    }

    private void SetArmorSet(string newValue)
    {
        if (!isServer)
        {
            CmdSetArmorSet(newValue);
            return;
        }

        Debug.Log("[CC] Setting armor set to " + newValue);
        string oldValue = currentArmorSet;
        currentArmorSet = newValue;

        OnArmorSetChanged(oldValue, newValue);
        SetTexture(currentTexture);
    }

    private string FindArmorSetName(ArmorSet armorSet)
    {
        foreach (var kvp in armorSetLookUp)
        {
            if (kvp.Value == armorSet)
            {
                Debug.Log("[CC] Found armor set name: " + kvp.Key);
                return kvp.Key;
            }
        }
        Debug.LogError("[CC] Armor set not found in lookup");
        return null;
    }

    /*
     * 
     * 
     * 
     * Hooks
     * 
     * 
     * 
     */

    private void OnArmorSetChanged(string oldValue, string newValue)
    {
        Debug.Log("[CC] Armor set changed from " + oldValue + " to " + newValue);

        if (string.IsNullOrEmpty(newValue))
        {
            //Debug.Log("[CC] Armor set is null or empty");
            return;
        }

        if (!isLocalPlayer)
        {
            Debug.Log("[CC] Not local player, not applying armor set");
            return;
        }
        if (newValue != null)
        {
            if (isServer)
            {
                RpcDisableArmorSet();
                RpcEnableArmorSet(armorSetLookUp.GetValueOrDefault(newValue));
                Debug.Log("[CC] Armor set applied on server");
            }
            else
            {
                CmdDisableArmorSet();
                CmdEnableArmorSet(armorSetLookUp.GetValueOrDefault(newValue));
                Debug.Log("[CC] Sending armor set command");
            }
        }
        else
        {
            Debug.Log("[CC] Armor set is null");
        }
    }

    /*
     * 
     * 
     * 
     * Commands
     * 
     * 
     * 
     */

    [Command(requiresAuthority = false)]
    public void CmdEnableArmorSet(ArmorSet armorSet)
    {
        RpcEnableArmorSet(armorSetLookUp.GetValueOrDefault(currentArmorSet));
    }

    [Command(requiresAuthority = false)]
    private void CmdDisableArmorSet()
    {
        RpcDisableArmorSet();
    }

    [Command(requiresAuthority = false)]
    private void CmdSetTexture(int index)
    {
        SetTexture(index);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetArmorSet(string armorSet)
    {
        SetArmorSet(armorSet);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetClass(int index)
    {
        SetClass(index);
    }

    [Command(requiresAuthority = false)]
    private void CmdSwitchGender()
    {
        SwitchGender();
    }

    /*
     * 
     * 
     * 
     * RPCs
     * 
     * 
     * 
     */

    [ClientRpc]
    private void RpcSetTexture(int index)
    {
        currentTexture = index;

        if(isLocalPlayer)
            styleText.text = "Style " + (currentTexture + 1);

        foreach (GameObject o in enabledObjects)
        {
            if (o.TryGetComponent(out SkinnedMeshRenderer smr))
            {
                smr.material = styles[index];
            }
        }
    }

    [ClientRpc]
    private void RpcUpdateClassText()
    {
        if(isLocalPlayer)
            classText.text = classes[currentClass].ToString();
    }

    [ClientRpc]
    private void RpcUpdateGenderText()
    {
        if (isLocalPlayer)
            genderText.text = ((PlayerSexEnum)currentGender).ToString();
    }

    [ClientRpc]
    private void RpcBuildLists()
    {
        BuildLists();
    }

    [ClientRpc]
    private void RpcEnableArmorSet(ArmorSet armorSet)
    {
        EnableArmorSet(armorSet);
    }

    [ClientRpc]
    private void RpcDisableArmorSet()
    {
        DisableArmorSet();
    }

    /*
     * 
     * 
     * 
     * Pulled from script provided with assets
     * 
     * 
     * 
     */

    private void BuildLists()
    {
        Debug.Log($"[CC] Building character lists for {name}");

        //build out male lists
        BuildList(male.headAllElements, "Male_Head_All_Elements");
        BuildList(male.headNoElements, "Male_Head_No_Elements");
        BuildList(male.eyebrow, "Male_01_Eyebrows");
        BuildList(male.facialHair, "Male_02_FacialHair");
        BuildList(male.torso, "Male_03_Torso");
        BuildList(male.arm_Upper_Right, "Male_04_Arm_Upper_Right");
        BuildList(male.arm_Upper_Left, "Male_05_Arm_Upper_Left");
        BuildList(male.arm_Lower_Right, "Male_06_Arm_Lower_Right");
        BuildList(male.arm_Lower_Left, "Male_07_Arm_Lower_Left");
        BuildList(male.hand_Right, "Male_08_Hand_Right");
        BuildList(male.hand_Left, "Male_09_Hand_Left");
        BuildList(male.hips, "Male_10_Hips");
        BuildList(male.leg_Right, "Male_11_Leg_Right");
        BuildList(male.leg_Left, "Male_12_Leg_Left");

        //build out female lists
        BuildList(female.headAllElements, "Female_Head_All_Elements");
        BuildList(female.headNoElements, "Female_Head_No_Elements");
        BuildList(female.eyebrow, "Female_01_Eyebrows");
        BuildList(female.facialHair, "Female_02_FacialHair");
        BuildList(female.torso, "Female_03_Torso");
        BuildList(female.arm_Upper_Right, "Female_04_Arm_Upper_Right");
        BuildList(female.arm_Upper_Left, "Female_05_Arm_Upper_Left");
        BuildList(female.arm_Lower_Right, "Female_06_Arm_Lower_Right");
        BuildList(female.arm_Lower_Left, "Female_07_Arm_Lower_Left");
        BuildList(female.hand_Right, "Female_08_Hand_Right");
        BuildList(female.hand_Left, "Female_09_Hand_Left");
        BuildList(female.hips, "Female_10_Hips");
        BuildList(female.leg_Right, "Female_11_Leg_Right");
        BuildList(female.leg_Left, "Female_12_Leg_Left");

        // build out all gender lists
        BuildList(allGender.all_Hair, "All_01_Hair");
        BuildList(allGender.all_Head_Attachment, "All_02_Head_Attachment");
        BuildList(allGender.headCoverings_Base_Hair, "HeadCoverings_Base_Hair");
        BuildList(allGender.headCoverings_No_FacialHair, "HeadCoverings_No_FacialHair");
        BuildList(allGender.headCoverings_No_Hair, "HeadCoverings_No_Hair");
        BuildList(allGender.chest_Attachment, "All_03_Chest_Attachment");
        BuildList(allGender.back_Attachment, "All_04_Back_Attachment");
        BuildList(allGender.shoulder_Attachment_Right, "All_05_Shoulder_Attachment_Right");
        BuildList(allGender.shoulder_Attachment_Left, "All_06_Shoulder_Attachment_Left");
        BuildList(allGender.elbow_Attachment_Right, "All_07_Elbow_Attachment_Right");
        BuildList(allGender.elbow_Attachment_Left, "All_08_Elbow_Attachment_Left");
        BuildList(allGender.hips_Attachment, "All_09_Hips_Attachment");
        BuildList(allGender.knee_Attachement_Right, "All_10_Knee_Attachement_Right");
        BuildList(allGender.knee_Attachement_Left, "All_11_Knee_Attachement_Left");
        BuildList(allGender.elf_Ear, "Elf_Ear");

        Debug.Log("[CC] Character lists built");

        SetClass(currentClass);
    }
    void BuildList(List<GameObject> targetList, string characterPart)
    {
        Transform[] rootTransform = gameObject.GetComponentsInChildren<Transform>();

        // declare target root transform
        Transform targetRoot = null;

        // find character parts parent object in the scene
        foreach (Transform t in rootTransform)
        {
            if (t.gameObject.name == characterPart)
            {
                targetRoot = t;
                break;
            }
        }

        // clears targeted list of all objects
        targetList.Clear();

        // check if target root is null
        if (targetRoot == null)
        {
            Debug.LogError($"[CC] Target root for '{characterPart}' is null");
            return;
        }

        // cycle through all child objects of the parent object
        for (int i = 0; i < targetRoot.childCount; i++)
        {
            // get child gameobject index i
            GameObject go = targetRoot.GetChild(i).gameObject;

            // disable child object
            go.SetActive(false);

            // add object to the targeted object list
            targetList.Add(go);
        }
    }

    [System.Serializable]
    public class CharacterObjectGroups
    {
        public List<GameObject> headAllElements = new();
        public List<GameObject> headNoElements = new();
        public List<GameObject> eyebrow = new();
        public List<GameObject> facialHair = new();
        public List<GameObject> torso = new();
        public List<GameObject> arm_Upper_Right = new();
        public List<GameObject> arm_Upper_Left = new();
        public List<GameObject> arm_Lower_Right = new();
        public List<GameObject> arm_Lower_Left = new();
        public List<GameObject> hand_Right = new();
        public List<GameObject> hand_Left = new();
        public List<GameObject> hips = new();
        public List<GameObject> leg_Right = new();
        public List<GameObject> leg_Left = new();
    }

    [System.Serializable]
    public class CharacterObjectListsAllGender
    {
        public List<GameObject> headCoverings_Base_Hair = new();
        public List<GameObject> headCoverings_No_FacialHair = new();
        public List<GameObject> headCoverings_No_Hair = new();
        public List<GameObject> all_Hair = new();
        public List<GameObject> all_Head_Attachment = new();
        public List<GameObject> chest_Attachment = new();
        public List<GameObject> back_Attachment = new();
        public List<GameObject> shoulder_Attachment_Right = new();
        public List<GameObject> shoulder_Attachment_Left = new();
        public List<GameObject> elbow_Attachment_Right = new();
        public List<GameObject> elbow_Attachment_Left = new();
        public List<GameObject> hips_Attachment = new();
        public List<GameObject> knee_Attachement_Right = new();
        public List<GameObject> knee_Attachement_Left = new();
        public List<GameObject> all_12_Extra = new();
        public List<GameObject> elf_Ear = new();
    }
}
