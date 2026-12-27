using System; using UnityEngine;
namespace InfiniteCity.Missions {
 [DisallowMultipleComponent] public sealed class MissionSequenceRunner:MonoBehaviour {
  [SerializeField] private MissionDefinition definition; [SerializeField] private MissionJournal journal; [SerializeField] private int reward; private int activeStep; private bool running,completed;
  public bool IsRunning=>running; public bool IsCompleted=>completed; public int ActiveStep=>activeStep; public event Action<int,int> ProgressChanged; public event Action<MissionDefinition> MissionFinished;
  public bool Begin(){if(definition==null||journal==null||running||completed||definition.Steps==null||definition.Steps.Length==0)return false;activeStep=0;running=true;ProgressChanged?.Invoke(activeStep,definition.Steps.Length);return true;}
  public bool CompleteActiveStep(){if(!running||definition==null)return false;var steps=definition.Steps;if(steps==null||activeStep>=steps.Length)return false;var step=steps[activeStep];journal.AddProgress(step.objectiveId,Mathf.Max(1,step.target),Mathf.Max(1,step.target));activeStep++;if(activeStep>=steps.Length){running=false;completed=true;MissionFinished?.Invoke(definition);}ProgressChanged?.Invoke(activeStep,steps.Length);return true;}
  public void Abort(){if(!running)return;running=false;activeStep=0;ProgressChanged?.Invoke(0,definition!=null&&definition.Steps!=null?definition.Steps.Length:0);}
 }
}