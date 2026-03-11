using DancingLineFanmade.Trigger;
using Sirenix.OdinInspector;
using UnityEngine;

public class ConvertToNewCamera : MonoBehaviour
{
    [Button("转换为新相机")]
    public void ConvertToNewCameraVoid()
    {
        // 寻找所有OldCameraTrigger组件
        OldCameraTrigger[] oldTriggers = FindObjectsByType<OldCameraTrigger>(sortMode: FindObjectsSortMode.None);
        
        CameraTrigger[] newTriggers = new CameraTrigger[oldTriggers.Length];
        for (int i = 0; i < oldTriggers.Length; i++)
        {
            newTriggers[i] = oldTriggers[i].gameObject.AddComponent<CameraTrigger>();
            newTriggers[i].SetInfo(oldTriggers[i].Offset, oldTriggers[i].Rotation, oldTriggers[i].Scale, oldTriggers[i].FieldOfView, oldTriggers[i].Duration, oldTriggers[i].Ease, oldTriggers[i].Mode, oldTriggers[i].OnFinished);
        }
    }
    
    [Button("调整新相机")]
    public void AdjustNewCamera()
    {
        // 寻找所有CameraTrigger组件
        CameraTrigger[] newTriggers = FindObjectsByType<CameraTrigger>(sortMode: FindObjectsSortMode.None);
        
        for (int i = 0; i < newTriggers.Length; i++)
        {
            newTriggers[i].Adjust(new Vector3(newTriggers[i].Rotation.x - 50f, newTriggers[i].Rotation.y, newTriggers[i].Rotation.z));
        }
    }
}
