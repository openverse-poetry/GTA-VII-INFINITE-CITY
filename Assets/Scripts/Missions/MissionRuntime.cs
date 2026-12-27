using System;
using System.Collections.Generic;
using UnityEngine;

namespace GTA7.Missions
{
    public enum MissionState { Available, Active, Completed, Failed }
    public enum ObjectiveState { Pending, Active, Completed }
    [Serializable] public sealed class ObjectiveDefinition
    {
        public string id;
        [TextArea] public string description;
        [Min(1)] public int requiredCount=1;
        public List<string> prerequisites=new List<string>();
    }
    [Serializable] public sealed class MissionDefinition
    {
        public string id, displayName;
        public List<ObjectiveDefinition> objectives=new List<ObjectiveDefinition>();
    }
    [Serializable] public sealed class ObjectiveProgress
    {
        public string id;
        public ObjectiveState state;
        public int count;
    }

    /// <summary>Prerequisite-aware mission objective graph with bounded progress.</summary>
    public sealed class MissionRuntime : MonoBehaviour
    {
        [SerializeField] private MissionDefinition definition;
        [SerializeField] private MissionState state=MissionState.Available;
        [SerializeField] private List<ObjectiveProgress> progress=new List<ObjectiveProgress>();
        public MissionState State=>state;
        public IReadOnlyList<ObjectiveProgress> Progress=>progress;
        public event Action<ObjectiveProgress> ObjectiveChanged;
        public event Action<MissionState> StateChanged;

        private void Awake()
        {
            if(definition==null) { enabled=false; return; }
            foreach(var d in definition.objectives)
                if(d!=null && !string.IsNullOrWhiteSpace(d.id) && Find(d.id)==null)
                    progress.Add(new ObjectiveProgress { id=d.id,state=ObjectiveState.Pending });
        }
        public bool StartMission()
        {
            if(state!=MissionState.Available || definition==null || definition.objectives.Count==0) return false;
            SetState(MissionState.Active); Refresh(); return true;
        }
        public bool AddProgress(string id,int amount=1)
        {
            if(state!=MissionState.Active || amount<=0) return false;
            var d=definition.objectives.Find(x=>x!=null && x.id==id);
            var p=Find(id);
            if(d==null || p==null || p.state==ObjectiveState.Completed || !PrerequisitesMet(d)) return false;
            p.state=ObjectiveState.Active; p.count=Mathf.Min(Mathf.Max(1,d.requiredCount),p.count+amount);
            if(p.count>=Mathf.Max(1,d.requiredCount)) p.state=ObjectiveState.Completed;
            ObjectiveChanged?.Invoke(p); Refresh();
            if(progress.TrueForAll(x=>x.state==ObjectiveState.Completed)) SetState(MissionState.Completed);
            return true;
        }
        public bool Fail()
        {
            if(state!=MissionState.Active) return false;
            SetState(MissionState.Failed); return true;
        }
        public void ResetMission()
        {
            foreach(var p in progress) { p.count=0; p.state=ObjectiveState.Pending; }
            SetState(MissionState.Available);
        }
        private void Refresh()
        {
            foreach(var d in definition.objectives) {
                var p=Find(d.id);
                if(p!=null && p.state==ObjectiveState.Pending && PrerequisitesMet(d)) p.state=ObjectiveState.Active;
            }
        }
        private bool PrerequisitesMet(ObjectiveDefinition d)
        {
            foreach(string id in d.prerequisites) {
                var p=Find(id); if(p==null || p.state!=ObjectiveState.Completed) return false;
            }
            return true;
        }
        private ObjectiveProgress Find(string id)=>progress.Find(x=>x.id==id);
        private void SetState(MissionState value)
        {
            if(state==value) return; state=value; StateChanged?.Invoke(state);
        }
    }
}