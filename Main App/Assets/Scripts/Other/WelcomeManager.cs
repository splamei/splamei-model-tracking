/*  Copyright 2026 Splamei
 *
 *  Licensed under the Apache License, Version 2.0 (the "License");
 *  you may not use this file except in compliance with the License.
 *  You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 *  Unless required by applicable law or agreed to in writing, software
 *  distributed under the License is distributed on an "AS IS" BASIS,
 *  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *  See the License for the specific language governing permissions and
 *  limitations under the License.
 */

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

    public ModelPointMapper modelPointMapper;

    public GameObject welcomeScreen;

    [Header("Pages")]
    public List<GameObject> pages;

    public AnimationClip pageShowAni;
    public AnimationClip pageHideAni;

    // Start is called before the first frame update
    void Start()
    {
        if (saveSystem.showedWelcomeVer == 1)
        {
            welcomeScreen.SetActive(false);
            avatarRoot.SetActive(true);
            udpReceiver.SetActive(true);
            aviManager.SetActive(true);
            sceneUI.SetActive(true);
        }
        else
        {
            Application.targetFrameRate = 60;
            welcomeScreen.SetActive(true);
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

    public void getAvatar()
    {
        avatarRoot.SetActive(true);
        aviManager.SetActive(true);
        udpReceiver.SetActive(true);

        toPage(3);
    }

    public void getTracker()
    {
        if (modelPointMapper.latency < 100f && !string.IsNullOrEmpty(modelPointMapper.bridgeId))
        {
            if (modelPointMapper.modelRoot != null)
            {
                toPage(6);
            }
            else
            {
                toPage(5);
            }
        }
        else
        {
            toPage(4);
        }
    }

    public void finish()
    {
        welcomeScreen.SetActive(false);
        sceneUI.SetActive(true);
        saveSystem.showedWelcomeVer = 1;
        saveSystem.save();
    }
}
