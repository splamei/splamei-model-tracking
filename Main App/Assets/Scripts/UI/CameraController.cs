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
 
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public SaveSystem saveSystem;
    public ModelPointMapper modelPointMapper;
    public Camera cameraObj;

    public GameObject settingsObj;

    private Vector3 moveVel = Vector3.zero;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (settingsObj.activeSelf)
        {
            return;
        }

        if (saveSystem.cameraFollowMe)
        {
            Vector3 cameraOffset = saveSystem.cameraPos;
            GameObject modelObj = modelPointMapper.modelRoot;
            Vector3 modelPos = modelObj.transform.position;

            Vector3 targetPos = modelPos + cameraOffset + new Vector3(0, 0, -2f);

            cameraObj.transform.position = Vector3.SmoothDamp(cameraObj.transform.position, targetPos, ref moveVel, 0.8f);
        }
        else
        {
            Vector3 cameraPos = saveSystem.cameraPos;

            float moveSpeed = 2f;

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                cameraPos.x += moveSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                cameraPos.x -= moveSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.UpArrow))
            {
                cameraPos.y -= moveSpeed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                cameraPos.y += moveSpeed * Time.deltaTime;
            }

            saveSystem.cameraPos = cameraPos;

            cameraPos.z -= 2;
            cameraObj.transform.position = cameraPos;
        }

        if (saveSystem.cameraLookAtMe)
        {
            GameObject modelObj = modelPointMapper.modelRoot;
            Vector3 targetPos = modelObj.transform.position + new Vector3(0, 10, 0);

            Vector3 lookDir = targetPos - cameraObj.transform.position;
            lookDir.y = 0;
            Quaternion rotation = Quaternion.LookRotation(lookDir);
            cameraObj.transform.rotation = Quaternion.Slerp(cameraObj.transform.rotation, rotation, Time.deltaTime / 0.8f);
        }
    }
}
