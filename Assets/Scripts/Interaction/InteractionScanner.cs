using UnityEngine;

namespace GTA7.Interaction
{
    public interface IWorldAction
    {
        string ActionLabel { get; }
        bool CanExecute(GameObject actor);
        void Execute(GameObject actor);
    }

    /// <summary>Throttled first-person ray targeting; interactables implement IWorldAction.</summary>
    public sealed class InteractionScanner : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private Transform actor;
        [SerializeField] private LayerMask layers=~0;
        [SerializeField,Min(.5f)] private float range=3f;
        [SerializeField,Min(.01f)] private float scanInterval=.08f;
        [SerializeField] private KeyCode interactKey=KeyCode.E;
        private float nextScan;
        private IWorldAction current;
        public IWorldAction Current=>current;
        public event System.Action<IWorldAction> TargetChanged;

        private void Awake()
        {
            if(viewCamera==null) viewCamera=Camera.main;
            if(actor==null) actor=transform;
        }
        private void Update()
        {
            if(Time.unscaledTime>=nextScan) { nextScan=Time.unscaledTime+scanInterval; Scan(); }
            if(current!=null && Input.GetKeyDown(interactKey) && current.CanExecute(actor.gameObject))
                current.Execute(actor.gameObject);
        }
        private void Scan()
        {
            IWorldAction found=null;
            if(viewCamera!=null && Physics.Raycast(viewCamera.transform.position,viewCamera.transform.forward,
                out RaycastHit hit,range,layers,QueryTriggerInteraction.Ignore))
            {
                foreach(var behaviour in hit.collider.GetComponentsInParent<MonoBehaviour>())
                    if(behaviour is IWorldAction action && action.CanExecute(actor.gameObject)) { found=action; break; }
            }
            if(!ReferenceEquals(current,found)) { current=found; TargetChanged?.Invoke(current); }
        }
        private void OnDisable()
        {
            if(current!=null) { current=null; TargetChanged?.Invoke(null); }
        }
    }
}