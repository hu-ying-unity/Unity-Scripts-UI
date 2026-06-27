using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class ModelViewerManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoPanel;
    public Text infoText;
    public Button closeButton;

    [Header("Camera Settings")]
    public float centerDistance = 2f;              // 飞到屏幕中央的距离（摄像机前方）
    public float moveToCenterDuration = 0.5f;
    public float pauseAfterCenter = 0.5f;
    public float moveToLeftDuration = 0.5f;
    public Vector3 leftOffset = new Vector3(-1.5f, 0f, 0f);
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Scale")]
    public float defaultTargetScale = 1f;

    [Header("Post Processing")]
    public GameObject globalVolume;

    [Header("Player")]
    public FPSController fpsController;

    [Header("Layer")]
    public LayerMask clickableLayer;

    private Camera mainCam;
    private GameObject currentModel;
    private ModelData currentData;
    private bool isAnimating = false;
    private bool isDisplayed = false;

    private List<GameObject> allModels = new List<GameObject>();

    // 主角的 CharacterController 组件引用
    private CharacterController playerCharacterController;

    void Start()
    {
        mainCam = Camera.main;
        infoPanel?.SetActive(false);
        if (globalVolume) globalVolume.SetActive(false);
        closeButton?.onClick.AddListener(HideModel);

        ModelData[] datas = FindObjectsOfType<ModelData>();
        foreach (var md in datas)
        {
            allModels.Add(md.gameObject);
        }

        // 获取主角身上的 CharacterController
        if (fpsController != null)
            playerCharacterController = fpsController.GetComponent<CharacterController>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isAnimating && !isDisplayed)
        {
            Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, clickableLayer))
            {
                ModelData data = hit.collider.GetComponent<ModelData>();
                if (data)
                {
                    Debug.Log("点击到模型：" + data.gameObject.name);
                    ShowModel(data.gameObject);
                }
            }
        }
    }

    public void ShowModel(GameObject model)
    {
        if (isAnimating || isDisplayed) return;

        currentModel = model;
        currentData = model.GetComponent<ModelData>();
        if (!currentData) return;

        // 锁定玩家控制（移动和视角）
        if (fpsController)
        {
            fpsController.enableMovement = false;
            fpsController.enableMouseLook = false;
        }

        // 禁用主角的 CharacterController，彻底阻止任何物理移动（防止飞起）
        if (playerCharacterController != null)
            playerCharacterController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 立即激活背景模糊
        if (globalVolume) globalVolume.SetActive(true);

        // 隐藏其他模型
        foreach (var m in allModels)
        {
            if (m != currentModel) m.SetActive(false);
        }

        StartCoroutine(AnimateModelToLeft());
    }

    IEnumerator AnimateModelToLeft()
    {
        isAnimating = true;

        // 目标缩放（优先使用模型自定义）
        float finalTargetScale = (currentData.customTargetScale > 0) ? currentData.customTargetScale : defaultTargetScale;
        Vector3 targetScaleVec = Vector3.one * finalTargetScale;
        Vector3 originalScale = currentModel.transform.localScale;

        // 目标中心距离（优先使用模型自定义）
        float actualCenterDistance = (currentData.customCenterDistance > 0) ? currentData.customCenterDistance : centerDistance;
        Vector3 targetCenterPos = mainCam.transform.position + mainCam.transform.forward * actualCenterDistance;

        // 第一阶段：移动到屏幕中央 + 缩放
        float elapsed = 0f;
        Vector3 startPos = currentModel.transform.position;
        Vector3 startScale = originalScale;
        while (elapsed < moveToCenterDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveToCenterDuration;
            float curvedT = moveCurve.Evaluate(t);
            currentModel.transform.position = Vector3.Lerp(startPos, targetCenterPos, curvedT);
            currentModel.transform.localScale = Vector3.Lerp(startScale, targetScaleVec, curvedT);
            yield return null;
        }
        currentModel.transform.position = targetCenterPos;
        currentModel.transform.localScale = targetScaleVec;

        // 停留
        if (pauseAfterCenter > 0)
            yield return new WaitForSeconds(pauseAfterCenter);

        // 第二阶段：左平移
        Vector3 leftTargetPos = targetCenterPos + mainCam.transform.right * leftOffset.x;
        elapsed = 0f;
        startPos = currentModel.transform.position;
        while (elapsed < moveToLeftDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveToLeftDuration;
            float curvedT = moveCurve.Evaluate(t);
            currentModel.transform.position = Vector3.Lerp(startPos, leftTargetPos, curvedT);
            yield return null;
        }
        currentModel.transform.position = leftTargetPos;

        isAnimating = false;
        isDisplayed = true;

        // 添加旋转组件
        ModelRotator rot = currentModel.GetComponent<ModelRotator>();
        if (rot == null) rot = currentModel.AddComponent<ModelRotator>();
        rot.rotateSpeed = 5f;

        // 显示 UI 面板
        infoPanel?.SetActive(true);
        if (infoText) infoText.text = currentData.description;

        Debug.Log("模型展示完成");
    }

    public void HideModel()
    {
        if (currentModel == null || isAnimating) return;

        // 立即关闭 UI 面板
        infoPanel?.SetActive(false);

        StartCoroutine(AnimateModelBack());
    }

    IEnumerator AnimateModelBack()
    {
        isAnimating = true;

        // 禁用旋转组件
        ModelRotator rotator = currentModel.GetComponent<ModelRotator>();
        if (rotator != null) rotator.enabled = false;

        Vector3 startPos = currentModel.transform.position;
        Vector3 targetPos = currentData.originalPosition;
        Vector3 startScale = currentModel.transform.localScale;
        Vector3 targetScaleVec = currentData.originalScale;
        Quaternion startRot = currentModel.transform.rotation;
        Quaternion targetRot = currentData.originalRotation;

        float elapsed = 0f;
        float totalDuration = moveToCenterDuration + moveToLeftDuration;
        while (elapsed < totalDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / totalDuration;
            float curvedT = moveCurve.Evaluate(t);
            currentModel.transform.position = Vector3.Lerp(startPos, targetPos, curvedT);
            currentModel.transform.localScale = Vector3.Lerp(startScale, targetScaleVec, curvedT);
            currentModel.transform.rotation = Quaternion.Slerp(startRot, targetRot, curvedT);
            yield return null;
        }

        // 确保最终状态正确
        currentModel.transform.position = targetPos;
        currentModel.transform.localScale = targetScaleVec;
        currentModel.transform.rotation = targetRot;

        // 恢复所有模型显示
        foreach (var m in allModels)
        {
            m.SetActive(true);
        }

        // 稍等一小段时间再关闭模糊
        yield return new WaitForSeconds(0.2f);

        // 关闭背景模糊
        if (globalVolume) globalVolume.SetActive(false);

        // 恢复玩家控制
        if (fpsController)
        {
            fpsController.enableMovement = true;
            fpsController.enableMouseLook = true;
        }

        // 重新启用主角的 CharacterController，并修正其位置（避免陷入地面或悬空）
        if (playerCharacterController != null)
        {
            playerCharacterController.enabled = true;
            // 可选：将主角微微抬起，避免卡入地面
            // 通过射线检测地面高度，调整主角 Y 轴
            RaycastHit hit;
            if (Physics.Raycast(playerCharacterController.transform.position + Vector3.up * 0.5f, Vector3.down, out hit, 2f))
            {
                Vector3 newPos = playerCharacterController.transform.position;
                newPos.y = hit.point.y;
                playerCharacterController.transform.position = newPos;
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (rotator != null) Destroy(rotator);

        currentModel = null;
        currentData = null;
        isDisplayed = false;
        isAnimating = false;

        Debug.Log("模型已归位，所有模型恢复显示，背景模糊已关闭");
    }
}