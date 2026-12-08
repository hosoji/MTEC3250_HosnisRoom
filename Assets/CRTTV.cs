using UnityEngine;

public class CRTTV : MonoBehaviour
{
    public MeshRenderer rend;
    private Material screenMat;
    private Material tvMat;
    private AudioSource audioSource;
    bool tvOn = false;

    [ColorUsage(showAlpha: false, hdr: true)]
    public Color on, standby;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        screenMat = rend.materials[0];
        tvMat = rend.materials[1];

        audioSource = GetComponent<AudioSource>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleTV();
            
        }
        
    }

    private void ToggleTV()
    {
        tvOn = !tvOn;

        if (tvOn)
        {
            screenMat.SetColor("_BaseColor", Color.white);
            screenMat.EnableKeyword("_EMISSION");
            audioSource.mute = false;
            tvMat.SetColor("_EmissionColor", on);
        }
        else
        {
            screenMat.SetColor("_BaseColor", Color.black);
            screenMat.DisableKeyword("_EMISSION");
            audioSource.mute = true;
            tvMat.SetColor("_EmissionColor", standby);

        }
        
    }
}
