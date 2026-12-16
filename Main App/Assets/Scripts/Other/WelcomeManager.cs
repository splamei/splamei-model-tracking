using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WelcomeManager : MonoBehaviour
{
    [Header("Managers")]
    public SaveSystem saveSystem;

    public GameObject avatarRoot;
    public GameObject udpReceiver;
    public GameObject aviManager;

    // Start is called before the first frame update
    void Start()
    {
        if (saveSystem.showedWelcomeVer == 1)
        {
            avatarRoot.SetActive(true);
            udpReceiver.SetActive(true);
            aviManager.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
