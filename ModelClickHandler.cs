using UnityEngine;
using UnityEngine.SceneManagement;

public class ModelClickHandler : MonoBehaviour
{
    void Update()
    {
        // 检测鼠标左键按下
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // 判断是否点击到了当前模型
                if (hit.transform.gameObject == gameObject)
                {
                    LoadTargetScene();
                }
            }
        }
    }

    void LoadTargetScene()
    {
        // 这里填写你要跳转的目标场景名称（需提前添加到 Build Settings）
        SceneManager.LoadScene("TargetScene");
    }
}