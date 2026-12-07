using UnityEngine;

[CreateAssetMenu(
    fileName = "CuepointPreloadAssets",
    menuName = "CUEPOINT/Preload Assets")]
public class CuepointPreloadAssets : ScriptableObject
{
    public GameObject[] corridorPrefabs;
    public GameObject[] playerPrefabs;
    public GameObject[] weaponPrefabs;
    public GameObject[] targetPrefabs;

    public RuntimeAnimatorController[] animatorControllers;
    public AnimationClip[] animationClips;

    public Material[] materials;
    public Texture[] textures;
    public Sprite[] sprites;

    public GameObject[] interfacePrefabs;

    public ShaderVariantCollection shaderVariants;

    public AudioClip[] audioClips;
}