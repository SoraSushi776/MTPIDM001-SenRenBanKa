using DancingLineFanmade.Level;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace DancingLineFanmade.Trigger
{
    public class OldCameraTrigger : MonoBehaviour
    {
        private OldCameraFollower follower;

        [SerializeField] private UnityEvent onFinished = new UnityEvent();
        [SerializeField] private bool addOffset = false;
        [SerializeField] private Vector3 offset = Vector3.zero;
        [SerializeField] private Vector3 rotation = new Vector3(54f, 45f, 0f);
        [SerializeField] private Vector3 scale = Vector3.one;
        [SerializeField, Range(0f, 179f)] private float fieldOfView = 80f;
        [SerializeField] private bool follow = true;
        [SerializeField, MinValue(0f)] private float duration = 2f;
        [SerializeField] private Ease ease = Ease.InOutSine;
        [SerializeField] private RotateMode mode = RotateMode.FastBeyond360;
        [SerializeField] private bool canBeTriggered = true;

        public UnityEvent OnFinished => onFinished;
        public bool AddOffset => addOffset;
        public Vector3 Offset => offset;
        public Vector3 Rotation => rotation;
        public Vector3 Scale => scale;
        [Range(0f, 179f)] public float FieldOfView => fieldOfView;
        public bool Follow => follow;
        [MinValue(0f)] public float Duration => duration;
        public Ease Ease => ease;
        public RotateMode Mode => mode;
        public bool CanBeTriggered => canBeTriggered;
        

        private void Start()
        {
            follower = OldCameraFollower.Instance;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && canBeTriggered)
            {
                follower.follow = follow;
                follower.Trigger(addOffset, offset, rotation, scale, fieldOfView, duration, ease, mode, onFinished);
            }
        }

        public void Trigger()
        {
            if (!canBeTriggered)
            {
                follower.follow = follow;
                follower.Trigger(addOffset, offset, rotation, scale, fieldOfView, duration, ease, mode, onFinished);
            }
        }
    }
}