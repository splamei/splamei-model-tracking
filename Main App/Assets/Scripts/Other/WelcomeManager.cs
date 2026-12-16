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
    public GameObject sceneUI;

    [Header("Pages")]
    public List<GameObject> pages;

    public AnimationClip pageShowAni;
    public AnimationClip pageHideAni;

    // Start is called before the first frame update
    void Start()
    {
        if (saveSystem.showedWelcomeVer == 1)
        {
            avatarRoot.SetActive(true);
            udpReceiver.SetActive(true);
            aviManager.SetActive(true);
            sceneUI.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (var page in pages)
        {
            if (page.activeSelf)
            {
                Animation pageAni = page.GetComponent<Animation>();
                if (pageAni != null)
                {
                    if (pageAni.clip == pageHideAni && !pageAni.isPlaying)
                    {
                        page.SetActive(false);
                    }
                }
            }
        }
    }

    public void toPage(int pageNum)
    {
        foreach (var page in pages)
        {
            if (page.activeSelf)
            {
                Animation animation = page.GetComponent<Animation>();
                if (animation != null)
                {
                    animation.clip = pageHideAni;
                    animation.Play();
                }
            }
        }

        var pageTarget = pages[pageNum];
        Animation animationTarget = pageTarget.GetComponent<Animation>();
        if (animationTarget != null)
        {
            pageTarget.SetActive(true);
            animationTarget.clip = pageShowAni;
            animationTarget.Play();
        }
    }
}
