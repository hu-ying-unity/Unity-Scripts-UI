using UnityEngine;

public class AnimationStateController : MonoBehaviour
{
    public FPSController fpsController;          // 拖入 FPSController 脚本
    public CharacterController characterController; // 拖入 CharacterController 组件

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (fpsController == null || characterController == null)
        {
            Debug.LogError("请在 Inspector 中分配 FPSController 和 CharacterController！");
        }
    }

    public void OnAnimationStart()
    {
        // 动画开始时禁用移动和碰撞控制
        if (fpsController != null) fpsController.enabled = false;
        if (characterController != null) characterController.enabled = false;
    }

    public void OnAnimationEnd()
    {
        // 1. 彻底移除 Animator 组件（这是导致位置被强制覆盖的根源）
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            Destroy(anim);
        }

        // 2. 如果有旧版 Animation 组件，也停止并移除
        Animation legacyAnim = GetComponent<Animation>();
        if (legacyAnim != null)
        {
            legacyAnim.Stop();
            Destroy(legacyAnim);
        }

        // 3. 如果有 Timeline，停止它（但保留组件）
        UnityEngine.Playables.PlayableDirector director = GetComponent<UnityEngine.Playables.PlayableDirector>();
        if (director != null && director.state == UnityEngine.Playables.PlayState.Playing)
        {
            director.Stop();
        }

        // 4. 恢复 CharacterController（先禁用再启用，强制刷新内部状态）
        if (characterController != null)
        {
            characterController.enabled = false;
            characterController.enabled = true;
            // 可选：将角色微降以贴紧地面（根据场景地面高度调整，这里简单下移 0.1）
            characterController.Move(Vector3.down * 0.1f);
            characterController.Move(Vector3.zero);
        }

        // 5. 恢复 FPSController（移动和视角输入）
        if (fpsController != null)
        {
            fpsController.enabled = true;
        }

        // 6. 重新锁定光标（FPSController 的 Start 中已做，但以防万一）
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }
}