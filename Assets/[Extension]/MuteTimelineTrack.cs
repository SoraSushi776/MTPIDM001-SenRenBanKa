using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using System.Collections.Generic;

[RequireComponent(typeof(PlayableDirector))]
public class MuteTimelineTrack : MonoBehaviour
{
    // 用于记录原本就没有被 Mute 的轨道，以便后续恢复
    private List<TrackAsset> modifiedTracks = new List<TrackAsset>();

    void Start()
    {
        PlayableDirector director = GetComponent<PlayableDirector>();
        if (director == null || director.playableAsset == null) return;

        TimelineAsset timeline = director.playableAsset as TimelineAsset;

        // 遍历根轨道寻找名为 "debug" 的组
        foreach (var track in timeline.GetRootTracks())
        {
            if (track is GroupTrack && track.name == "debug")
            {
                // 如果当前没被 Mute，记录下来以便恢复
                //unity操你妈
                
                if (!track.muted)
                {
                    track.muted = true;
                    modifiedTracks.Add(track);
                    //Debug.Log($"[Timeline] 已临时禁用轨道组: {track.name}");
                }
            }
        }

        // 只有在发生修改时才重建图表
        if (modifiedTracks.Count > 0)
        {
            director.RebuildGraph();
        }
    }

    private void OnDestroy()
    {
        // 游戏停止或对象销毁时，恢复原始状态
        foreach (var track in modifiedTracks)
        {
            if (track != null)
            {
                track.muted = false;
            }
        }
        
        // 建议在编辑器下标记资源为 Dirty 以确保状态正确同步（可选）
        #if UNITY_EDITOR
        if (modifiedTracks.Count > 0)
        {
            UnityEditor.EditorUtility.SetDirty(GetComponent<PlayableDirector>().playableAsset);
        }
        #endif
    }
}