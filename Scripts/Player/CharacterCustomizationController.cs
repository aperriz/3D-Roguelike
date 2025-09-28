using System.Collections.Generic;
using Mirror;
using TMPro;
using UnityEngine;
using PlayerClassEnum = Player.PlayerEnums.PlayerClassEnum;
using PlayerSexEnum = Player.PlayerEnums.PlayerSexEnum;
using System.Runtime.InteropServices;

public class CharacterCustomizationController : NetworkBehaviour
{
    [Header("Character Style")]
    [SerializeField] List<Material> textures = new();
    [SyncVar][SerializeField][ReadOnly] int currentTexture = 0;

    [Header("Character Class")]
    [SerializeField] List<byte> classes = new();
    [SyncVar][SerializeField][ReadOnly] int currentClass = 0;
    [SerializeField] Avatar humanAvatar;
    [SerializeField] Avatar brAvatar;
    
    [Header("Character Gender")]
    [SyncVar][SerializeField][ReadOnly] byte currentGender = 0;

    [Header("Character Meshes")]
    [Header("Male Meshes")]
    [SerializeField] Mesh mageMesh_m;
    [SerializeField] Mesh warriorMesh_m;
    [SerializeField] Mesh paladinMesh_m;
    [SerializeField] Mesh clericMesh_m;
    [SerializeField] Mesh rogueMesh_m;

    [Header("Female Meshes")]
    [SerializeField] Mesh mageMesh_f;
    [SerializeField] Mesh warriorMesh_f;
    [SerializeField] Mesh paladinMesh_f;
    [SerializeField] Mesh clericMesh_f;
    [SerializeField] Mesh rogueMesh_f;

    [Header("Models")]
    [SerializeField] GameObject humanModel;
    [SerializeField] GameObject brModel;
    [SerializeField] GameObject humanSub;
    [SerializeField] GameObject brSub;
    [SerializeField] SkinnedMeshRenderer humanMeshRenderer;
    [SerializeField] SkinnedMeshRenderer brMeshRenderer;

    [Header("UI")]
    [SerializeField] TMP_Text styleText;
    [SerializeField] TMP_Text classText;
    [SerializeField] TMP_Text genderText;

    [Header("Misc Components")]
    [SerializeField] Animator animator;

    GameObject playerCam;

    private void Start()
    {
        if (!isLocalPlayer)
        {
            return;
        }

        //playerCam = transform.GetChild(0).gameObject;

        humanSub = humanModel.transform.GetChild(0).gameObject;
        brSub = brModel.transform.GetChild(0).gameObject;

        humanMeshRenderer = humanSub.GetComponent<SkinnedMeshRenderer>();
        brMeshRenderer = brSub.GetComponent<SkinnedMeshRenderer>();

        animator = GetComponent<Animator>();

    }

    private void OnEnable()
    {
        //Debug.Log(humanModel.transform.childCount);
        //Debug.Log(brModel.transform.childCount);
    }

    private void Update()
    {
        if (!isLocalPlayer)
        {
            if (playerCam != null)
            {
                Destroy(playerCam);
            }

            return;
        }

        if (playerCam)
        {
            if (!playerCam.activeSelf)
            {
                playerCam.SetActive(true);
                //Debug.Log("Camera re-enabled");
            }
        }
    }

    public void NextTexture()
    {
        currentTexture++;
        if (currentTexture >= textures.Count)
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
            currentTexture = textures.Count - 1;
        }

        SetTexture(currentTexture);
    }

    private void SetTexture(int index)
    {
        currentTexture = index;
        styleText.text = "Style " + (currentTexture + 1);

        if (humanModel.activeSelf)
        {
            humanMeshRenderer.material = textures[currentTexture];
        }
        else
        {
            if(currentGender == (byte)PlayerSexEnum.FEMALE && currentClass == (int)PlayerClassEnum.CLERIC)
            {
                Material[] materials = brMeshRenderer.materials;
                materials.SetValue(textures[currentTexture], 0);
                
                brMeshRenderer.materials = materials;
            }
            else
            {
                Material[] materials = brMeshRenderer.materials;
                materials.SetValue(textures[currentTexture], 0);

                brMeshRenderer.materials = materials;
            }
        }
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
        int oldClass = currentClass;
        currentClass = index;
        PlayerClassEnum playerClass = (PlayerClassEnum)classes[index];
        
        if(playerClass == PlayerClassEnum.CLERIC || playerClass == PlayerClassEnum.PALADIN)
        {
            Material[] materials = brMeshRenderer.materials;

            materials.SetValue(textures[0], 0);
            materials.SetValue(textures[0], 1);

            brMeshRenderer.materials = materials;
        }
        else
        {
            humanMeshRenderer.material = textures[0];
        }

        if (humanMeshRenderer == null)
        {
            Debug.LogError("Human mesh renderer not found!");
            humanMeshRenderer = humanModel.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>();
            Debug.Log(humanSub.name);
        }

        if (brMeshRenderer == null)
        {
            Debug.LogError("BR mesh renderer not found!");
            brMeshRenderer = brModel.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>();
            Debug.Log(brSub.name);
        }

        switch (playerClass)
        {
            case PlayerClassEnum.MAGE:
                animator.avatar = humanAvatar;

                SetTexture(0);

                if (currentGender == (byte)PlayerSexEnum.MALE)
                {
                    humanMeshRenderer.sharedMesh = mageMesh_m;
                }
                else
                {
                    humanMeshRenderer.sharedMesh = mageMesh_f;
                }
                classText.text = "Mage";

                humanModel.SetActive(true);
                brModel.SetActive(false);

                break;
            case PlayerClassEnum.WARRIOR:
                animator.avatar = humanAvatar;

                SetTexture(0);

                if (currentGender == (byte)PlayerSexEnum.MALE)
                {
                    humanMeshRenderer.sharedMesh = warriorMesh_m;
                }
                else
                {
                    humanMeshRenderer.sharedMesh = warriorMesh_f;
                }
                classText.text = "Warrior";

                humanModel.SetActive(true);
                brModel.SetActive(false);

                break;
            case PlayerClassEnum.ROGUE:
                animator.avatar = humanAvatar;

                SetTexture(0);

                if (currentGender == (byte)PlayerSexEnum.MALE)
                {
                    humanMeshRenderer.sharedMesh = rogueMesh_m;
                }
                else
                {
                    humanMeshRenderer.sharedMesh = rogueMesh_f;
                }
                classText.text = "Rogue";

                humanModel.SetActive(true);
                brModel.SetActive(false);

                break;
            case PlayerClassEnum.CLERIC:
                animator.avatar = brAvatar;

                SetTexture(0);

                if (currentGender == (byte)PlayerSexEnum.MALE)
                {
                    brMeshRenderer.sharedMesh = clericMesh_m;
                }
                else
                {
                    brMeshRenderer.sharedMesh = clericMesh_f;
                }
                classText.text = "Cleric";

                // Set model to dwarf
                brModel.SetActive(true);
                humanModel.SetActive(false);

                break;
            case PlayerClassEnum.PALADIN:

                animator.avatar = brAvatar;

                SetTexture(0);

                if (currentGender == (byte)PlayerSexEnum.MALE)
                {
                    brMeshRenderer.sharedMesh = paladinMesh_m;
                }
                else
                {
                    brMeshRenderer.sharedMesh = paladinMesh_f;
                }
                classText.text = "Paladin";

                // Set model to dwarf
                brModel.SetActive(true);
                humanModel.SetActive(false);

                break;
            default:
                Debug.LogError("Invalid class " + playerClass);
                break;
        }
    }

    public void SwitchGender()
    {
        if ((PlayerSexEnum)currentGender == PlayerSexEnum.MALE)
        {
            currentGender = (byte)PlayerSexEnum.FEMALE;
            SetClass(currentClass);
            genderText.text = "Female";
        }
        else
        {
            currentGender = (byte)PlayerSexEnum.MALE;
            SetClass(currentClass);
            genderText.text = "Male";
        }
    }
}
