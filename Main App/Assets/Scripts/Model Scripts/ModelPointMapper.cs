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

using System;
using System.Collections.Generic;
using UnityEngine;

public class ModelPointMapper : MonoBehaviour
{
    public SaveSystem saveSystem;
    public UdpReceiver udpReceiver;
    public AviModelImporterSpawner modelImporterSpawner;
    public GameObject modelRoot;
    public Animator modelAni;

    private Vector3 rootOffset;
    private Quaternion lastTargetRotation;
    private bool calibrated = false;
    private bool currentlyCalibrating = false;

    public float scale = 1.0f;
    public float headOffset = 0.15f;
    public float smoothSpeed = 10.0f;

    public Vector3 trackerAnchor;
    public Vector3 unityAnchor;

    public float latency = 0;
    public int bridgeFrame;
    public string bridgeName;
    public string bridgeId;

    private Dictionary<GameObject, Vector3> velocities = new Dictionary<GameObject, Vector3>();

    public GameObject head, neck, spine;
    public GameObject shoulderL, shoulderR;
    public GameObject elbowL, elbowR;
    public GameObject wristL, wristR;
    public GameObject handL, handR;

    public GameObject hipL, hipR;
    public GameObject kneeL, kneeR;
    public GameObject ankleL, ankleR;
    public GameObject footL, footR;


    public float headScale;
    public float elbowScaleL, elbowScaleR;
    public float wristScaleL, wristScaleR;
    public float handScaleL, handScaleR;
    public float kneeScaleL, kneeScaleR;
    public float ankleScaleL, ankleScaleR;
    public float footScaleL, footScaleR;

    public List<GameObject> jointObjects = new List<GameObject>();

    [Header("Warning indicators")]
    public Animation poorConnectionAnimation;
    public float poorConnectionDisplayCooldown = 0f;
    public AnimationClip poorConnectionAnimationStart, poorConnectionAnimationEnd, poorConnectionAnimationCancel;
    public Animation lostConnectionAnimation;
    public AnimationClip lostConnectionAnimationStart, lostConnectionAnimationEnd;
    public bool showingPoorConnection, showingLostConnection;

    // Start is called before the first frame update
    void Start()
    {
        head = createSphere();
        neck = createSphere();
        spine = createSphere();

        shoulderL = createSphere();
        shoulderR = createSphere();

        elbowL = createSphere();
        elbowR = createSphere();

        wristL = createSphere();
        wristR = createSphere();

        handL = createSphere();
        handR = createSphere();

        hipL = createSphere();
        hipR = createSphere();

        kneeL = createSphere();
        kneeR = createSphere();

        ankleL = createSphere();
        ankleR = createSphere();

        footL = createSphere();
        footR = createSphere();
    }

    // Update is called once per frame
    void Update()
    {
        // What the actual f*ck is this spagetti code
        if (lostConnectionAnimation.gameObject.activeSelf && poorConnectionAnimation.gameObject.activeSelf && !poorConnectionAnimation.isPlaying)
        {
            poorConnectionAnimation.gameObject.SetActive(false);
            showingPoorConnection = false;
        }

        if (!showingLostConnection && lostConnectionAnimation.gameObject.activeSelf && !lostConnectionAnimation.isPlaying)
        {
            lostConnectionAnimation.gameObject.SetActive(false);
        }
        if (!showingPoorConnection && poorConnectionAnimation.gameObject.activeSelf && !poorConnectionAnimation.isPlaying)
        {
            poorConnectionAnimation.gameObject.SetActive(false);
        }

        if (!poorConnectionAnimation.gameObject.activeSelf && latency >= 1000f && !lostConnectionAnimation.gameObject.activeSelf)
        {
            poorConnectionAnimation.gameObject.SetActive(true);
            poorConnectionAnimation.clip = poorConnectionAnimationStart;
            poorConnectionAnimation.Play();
            showingPoorConnection = true;

            poorConnectionDisplayCooldown = 0.01f;
        }
        else if (!lostConnectionAnimation.gameObject.activeSelf && latency > 1500f && poorConnectionAnimation.gameObject.activeSelf)
        {
            poorConnectionAnimation.clip = poorConnectionAnimationCancel;
            poorConnectionAnimation.Play();
            showingPoorConnection = false;

            lostConnectionAnimation.gameObject.SetActive(true);
            lostConnectionAnimation.clip = lostConnectionAnimationStart;
            lostConnectionAnimation.Play();
            showingLostConnection = true;

            poorConnectionDisplayCooldown = 0f;
        }
        else if (latency < 1000f)
        {
            if (poorConnectionAnimation.gameObject.activeSelf)
            {
                if (poorConnectionDisplayCooldown > 0)
                {
                    poorConnectionDisplayCooldown += Time.deltaTime;
                    if (poorConnectionDisplayCooldown > 4f)
                    {
                        poorConnectionDisplayCooldown = 0f;
                    }
                }
                else
                {
                    poorConnectionAnimation.clip = poorConnectionAnimationEnd;
                    poorConnectionAnimation.Play();
                    showingPoorConnection = false;
                }
            }

            if (lostConnectionAnimation.gameObject.activeSelf)
            {
                lostConnectionAnimation.clip = lostConnectionAnimationEnd;
                lostConnectionAnimation.Play();
                showingLostConnection = false;
            }
        }
        else if (showingPoorConnection && !showingLostConnection)
        {
            poorConnectionDisplayCooldown = 0.01f;
        }

        if (!currentlyCalibrating)
        {
            scale = GlobalData.getSettingsDataFloat(saveSystem, GlobalData.settingsData.scale);
        }

        if (udpReceiver == null || !udpReceiver.hasData() || modelRoot == null)
        {
            return;
        }

        if (currentlyCalibrating)
        {
            return;
        }

        if (!udpReceiver.hadValidData)
        {
            return;
        }

        if (!GlobalData.getSettingsDataBool(saveSystem, GlobalData.settingsData.modelShowOnDisconnect))
        {
            if (latency >= 3000f && modelRoot.activeSelf)
            {
                modelRoot.SetActive(false);
                return;
            }
            else if (latency < 3000f && !modelRoot.activeSelf)
            {
                modelRoot.SetActive(true);
            }
        }
        else if (!modelRoot.activeSelf)
        {
            modelRoot.SetActive(true);
        }

        var p = udpReceiver.getLatest();

        latency = (float)Math.Round((TimeSpan.FromTicks(DateTime.UtcNow.Ticks) - TimeSpan.FromTicks(p.timestampG)).TotalMilliseconds, 2);
        bridgeFrame = p.frame;
        bridgeId = p.identifier;
        bridgeName = p.friendlyName;

        Vector3 hipPos = new Vector3(p.spineBase.x, p.spineBase.y, p.spineBase.z);

        if (!calibrated)
        {
            rootOffset = transform.position - hipPos;
            calibrated = true;
        }

        Vector3 spineL = toUnityPos(p.spineBase);
        Vector3 neckL  = toUnityPos(p.neck);
        Vector3 headPos = neckL + ((neckL - spineL).normalized * headOffset);
        head.transform.position = Vector3.Lerp(
            head.transform.position,
            headPos + rootOffset,
            Time.deltaTime * 15f
        );

        Vector3 forward = modelRoot.transform.forward;

        Vector3 neckForward = (neckL - spineL).normalized;

        Vector3 blendedForward = Vector3.Slerp(forward, neckForward, 0.3f);

        Quaternion targetRot = Quaternion.LookRotation(blendedForward, Vector3.up);

        head.transform.rotation = Quaternion.Slerp(
            head.transform.rotation,
            targetRot,
            Time.deltaTime * 10f
        );

        UdpReceiver.Vec3 zero = new UdpReceiver.Vec3();
        //setSpherePos(head, p.head, rootOffset);
        setSpherePos(neck, p.neck, rootOffset, 0, zero);
        setSpherePos(spine, p.spineBase, rootOffset, 0, zero);

        setSpherePos(shoulderL, p.shoulderLeft, rootOffset, 0, p.shoulderLeft);
        setSpherePos(shoulderR, p.shoulderRight, rootOffset, 0, p.shoulderRight);

        setSpherePos(elbowL, p.elbowLeft, rootOffset, elbowScaleL, p.shoulderLeft);
        setSpherePos(elbowR, p.elbowRight, rootOffset, elbowScaleR, p.shoulderRight);

        setSpherePos(wristL, p.wristLeft, rootOffset, wristScaleL, p.shoulderLeft);
        setSpherePos(wristR, p.wristRight, rootOffset, wristScaleR, p.shoulderRight);

        setSpherePos(handL, p.handLeft, rootOffset, handScaleL, p.shoulderLeft);
        setSpherePos(handR, p.handRight, rootOffset, handScaleR, p.shoulderRight);

        setSpherePos(hipL, p.hipLeft, rootOffset, 0, p.hipLeft);
        setSpherePos(hipR, p.hipRight, rootOffset, 0, p.hipRight);

        setSpherePos(kneeL, p.kneeLeft, rootOffset, kneeScaleL, p.hipLeft);
        setSpherePos(kneeR, p.kneeRight, rootOffset, kneeScaleR, p.hipRight);

        setSpherePos(ankleL, p.ankleLeft, rootOffset, ankleScaleL, p.hipLeft);
        setSpherePos(ankleR, p.ankleRight, rootOffset, ankleScaleR, p.hipRight);

        setSpherePos(footL, p.ankleLeft, rootOffset, footScaleL, p.hipLeft);
        setSpherePos(footR, p.ankleRight, rootOffset, footScaleR, p.hipRight);
        footL.transform.rotation = Quaternion.Euler(0, 180, 0);
        footR.transform.rotation = Quaternion.Euler(0, 180, 0);

        Vector3 hip = toUnityPos(p.spineBase);

        Vector3 shoulderDir = (shoulderR.transform.position - shoulderL.transform.position).normalized;
        Vector3 hipForward = (hip - ((toUnityPos(p.hipLeft) + toUnityPos(p.hipRight)) * 0.5f)).normalized;

        forward = Vector3.Slerp(hipForward, Vector3.Cross(shoulderDir, Vector3.up), 0.7f);

        if (forward.sqrMagnitude > 0.0001f)
        {
            lastTargetRotation = Quaternion.LookRotation(forward, Vector3.up);
        }

        modelRoot.transform.rotation = Quaternion.Slerp(modelRoot.transform.rotation, lastTargetRotation, Time.deltaTime * smoothSpeed);
    }

    private GameObject createSphere()
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.transform.localScale = Vector3.one * 0.15f;
        
        MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }

        jointObjects.Add(obj);

        return obj;
    }

    private void setSpherePos(GameObject obj, UdpReceiver.Vec3 v, Vector3 offset, float localScale, UdpReceiver.Vec3 anchorPoint)
    {
        if (obj == null) { return; }

        float deadzone = GlobalData.getSettingsDataFloat(saveSystem, GlobalData.settingsData.deadzone);//0.005f;
        float maxMovement = GlobalData.getSettingsDataFloat(saveSystem, GlobalData.settingsData.maxMovement);//0.4f;
        float smoothTime = GlobalData.getSettingsDataFloat(saveSystem, GlobalData.settingsData.smoothing);//0.05f;

        UdpReceiver.Vec3 zero = new UdpReceiver.Vec3();
        Vector3 initalPos;
        if (!anchorPoint.Equals(zero))
        {
            initalPos = applyScaleToJoint(toUnityPosNoScale2(anchorPoint), toUnityPosNoScale2(v), localScale);
        }
        else
        {
            initalPos = toUnityPosNoScale2(v);
        }

        Vector3 target = (initalPos + offset) * scale;
        Quaternion quaternion = new Quaternion(v.xR, v.yR, v.zR, 0);

        if (!velocities.ContainsKey(obj))
        {
            velocities[obj] = Vector3.zero;
        }

        Vector3 currentPos = obj.transform.position;

        Vector3 movementSize = target - currentPos;
        if (movementSize.magnitude < deadzone)
        {
            return;
        }

        if (movementSize.magnitude > maxMovement)
        {
            target = currentPos + (movementSize.normalized * maxMovement);
        }

        Vector3 vel = velocities[obj];

        Vector3 smoothed = Vector3.SmoothDamp(
            currentPos,
            target,
            ref vel,
            smoothTime
        );

        obj.transform.position = smoothed;
        obj.transform.rotation = quaternion;

        velocities[obj] = vel;
    }

    private Vector3 toUnityPos(UdpReceiver.Vec3 v)
    {
        return new Vector3(v.x, v.y, -v.z) * scale;
    }

    private Vector3 toUnityPosNoScale(UdpReceiver.Vec3 v)
    {
        return new Vector3(v.x, v.y, -v.z);
    }

    private Vector3 toUnityPosNoScale2(UdpReceiver.Vec3 v)
    {
        return new Vector3(-v.x, v.y, v.z);
    }

    public void reBaseCalibrate()
    {
        calibrated = false;
        rootOffset = Vector3.zero;
    }

    public void beginCalibration()
    {
        currentlyCalibrating = true;
        modelImporterSpawner.triggerModelSwap(false, false);
    }

    public void endCalibration()
    {
        currentlyCalibrating = false;
        scale = 1;

        var p = udpReceiver.getLatest();

        modelRoot.transform.rotation = Quaternion.identity;
        modelRoot.transform.position = (toUnityPosNoScale(p.ankleLeft) + toUnityPosNoScale(p.ankleRight)) / 2f;

        float trackerShoulderY = (toUnityPosNoScale(p.shoulderLeft).y + toUnityPosNoScale(p.shoulderRight).y) / 2f;
        float trackerFootY = (toUnityPosNoScale(p.ankleLeft).y + toUnityPosNoScale(p.ankleRight).y) / 2f;
        float trackerHeadY = toUnityPosNoScale(p.head).y;

        float trackerHeight = 0;
        //if (GlobalData.getSettingsDataBool(saveSystem, GlobalData.settingsData.headRotationFromBridge)) { trackerHeight = trackerHeadY - trackerFootY; }
        //else { trackerHeight = trackerShoulderY - trackerFootY; }
        trackerHeight = trackerHeadY - trackerFootY;

        float modelShoulderY = (getModelBonePos(HumanBodyBones.LeftUpperArm).y + getModelBonePos(HumanBodyBones.RightUpperArm).y) / 2f;
        float modelFootY = (getModelBonePos(HumanBodyBones.LeftFoot).y + getModelBonePos(HumanBodyBones.RightFoot).y) / 2f;
        float modelHeadY = getModelBonePos(HumanBodyBones.Head).y;

        float modelHeight = 0;
        //if (GlobalData.getSettingsDataBool(saveSystem, GlobalData.settingsData.headRotationFromBridge)) { modelHeight = modelHeadY - modelFootY; }
        //else { modelHeight = modelShoulderY - modelFootY; }
        modelHeight = modelHeadY - modelFootY;

        //if (GlobalData.getSettingsDataBool(saveSystem, GlobalData.settingsData.headRotationFromBridge)) { scale = modelHeight / trackerHeight; }
        //else { scale = (modelHeight / trackerHeight) + 0.2f; }
        scale = modelHeight / trackerHeight;

        if (scale <= 0.001f || float.IsInfinity(scale) || float.IsNaN(scale)) { scale = 0.001f; }
        GlobalData.setSettingsDataFloat(saveSystem, GlobalData.settingsData.scale, scale);

        trackerAnchor = new Vector3(
            (toUnityPosNoScale(p.ankleLeft).x + toUnityPosNoScale(p.ankleRight).x) / 2f,
            trackerFootY,
            (toUnityPosNoScale(p.ankleLeft).z + toUnityPosNoScale(p.ankleRight).z) / 2f
        );

        unityAnchor = new Vector3(
            (getModelBonePos(HumanBodyBones.LeftFoot).x + getModelBonePos(HumanBodyBones.RightFoot).x) / 2f,
            modelFootY,
            (getModelBonePos(HumanBodyBones.LeftFoot).z + getModelBonePos(HumanBodyBones.RightFoot).z) / 2f
        );

        // --

        elbowScaleL = getScaleForJoint(toUnityPosNoScale(p.shoulderLeft), getModelBonePos(HumanBodyBones.LeftUpperArm), toUnityPosNoScale(p.elbowLeft)) / 2f;
        wristScaleL = getScaleForJoint(toUnityPosNoScale(p.shoulderLeft), getModelBonePos(HumanBodyBones.LeftLowerArm), toUnityPosNoScale(p.wristLeft)) / 2f;
        handScaleL = getScaleForJoint(toUnityPosNoScale(p.shoulderLeft), getModelBonePos(HumanBodyBones.LeftHand), toUnityPosNoScale(p.handLeft)) / 2f;

        elbowScaleR = getScaleForJoint(toUnityPosNoScale(p.shoulderRight), getModelBonePos(HumanBodyBones.RightUpperArm), toUnityPosNoScale(p.elbowRight)) / 2f;
        wristScaleR = getScaleForJoint(toUnityPosNoScale(p.shoulderRight), getModelBonePos(HumanBodyBones.RightLowerArm), toUnityPosNoScale(p.wristRight)) / 2f;
        handScaleR = getScaleForJoint(toUnityPosNoScale(p.shoulderRight), getModelBonePos(HumanBodyBones.RightHand), toUnityPosNoScale(p.handRight)) / 2f;

        kneeScaleL = getScaleForJointY(toUnityPosNoScale(p.hipLeft), getModelBonePos(HumanBodyBones.LeftUpperLeg), toUnityPosNoScale(p.kneeLeft)) / 2f;
        ankleScaleL = getScaleForJointY(toUnityPosNoScale(p.hipLeft), getModelBonePos(HumanBodyBones.LeftLowerLeg), toUnityPosNoScale(p.ankleLeft)) / 2f;
        footScaleL = getScaleForJointY(toUnityPosNoScale(p.hipLeft), getModelBonePos(HumanBodyBones.LeftFoot), toUnityPosNoScale(p.footLeft)) / 2f;

        kneeScaleR = getScaleForJointY(toUnityPosNoScale(p.hipRight), getModelBonePos(HumanBodyBones.RightUpperLeg), toUnityPosNoScale(p.kneeRight)) / 2f;
        ankleScaleR = getScaleForJointY(toUnityPosNoScale(p.hipRight), getModelBonePos(HumanBodyBones.RightLowerLeg), toUnityPosNoScale(p.ankleRight)) / 2f;
        footScaleR = getScaleForJointY(toUnityPosNoScale(p.hipRight), getModelBonePos(HumanBodyBones.RightFoot), toUnityPosNoScale(p.footRight)) / 2f;

        // --

        modelImporterSpawner.triggerModelSwap(true, false);
    }

    private Vector3 getModelBonePos(HumanBodyBones bone)
    {
        Vector3 ogPos =  modelAni.GetBoneTransform(bone).position;
        return new Vector3(ogPos.x, ogPos.y, ogPos.z);
    }

    private float getScaleForJoint(Vector3 originPoint, Vector3 modelJointPos, Vector3 trackerJoinPos)
    {
        Vector3 anchoredPointyModel = modelJointPos - originPoint;
        Vector3 anchoredPointyTracker = trackerJoinPos - originPoint;

        float scale = divide(anchoredPointyTracker.x, anchoredPointyModel.x);
        return scale;
    }

    private float getScaleForJointY(Vector3 originPoint, Vector3 modelJointPos, Vector3 trackerJoinPos)
    {
        Vector3 anchoredPointyModel = modelJointPos - originPoint;
        Vector3 anchoredPointyTracker = trackerJoinPos - originPoint;

        float scale = divide(anchoredPointyTracker.y, anchoredPointyModel.y);
        return scale;
    }

    private float divide(float numberOne, float numberTwo)
    {
        if (float.IsInfinity(numberOne) || float.IsNaN(numberOne)) { return 0; }
        if (float.IsInfinity(numberTwo) || float.IsNaN(numberTwo)) { return 0; }

        if (numberOne == 0f || numberTwo == 0f) { return 0; }

        return numberOne / numberTwo;
    }

    public Vector3 applyScaleToJoint(Vector3 anchorPoint, Vector3 trackerJoint, float scale)
    {
        Vector3 anchoredPoint = trackerJoint - anchorPoint;
        Vector3 finalAnchoredPoint = new Vector3(divide(anchoredPoint.x, scale), divide(anchoredPoint.y, scale), divide(anchoredPoint.z, scale));
        return finalAnchoredPoint + anchorPoint;
    }
}
