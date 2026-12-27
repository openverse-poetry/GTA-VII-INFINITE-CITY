using System;
using UnityEngine;

namespace GTA7.Vehicles
{
    [Serializable] public struct VehicleDamageSnapshot
    {
        public float engine, body, tires;
        public bool totaled;
    }

    /// <summary>Independent engine, body and tire health model for vehicle physics and repair systems.</summary>
    public sealed class VehicleDamageModel : MonoBehaviour
    {
        [SerializeField,Range(0,100)] private float engineHealth=100, bodyHealth=100, tireHealth=100;
        [SerializeField,Min(.01f)] private float engineScale=1, bodyScale=1, tireScale=.35f;
        public float EngineHealth=>engineHealth;
        public float BodyHealth=>bodyHealth;
        public float TireHealth=>tireHealth;
        public bool IsTotaled=>engineHealth<=0 || bodyHealth<=0;
        public float EngineOutput=>IsTotaled?0:Mathf.Lerp(.2f,1f,engineHealth/100f);
        public event Action<VehicleDamageSnapshot> Changed;
        public event Action Totaled;

        public void ApplyCollision(float impactSpeed,Vector3 localPoint,float massFactor=1)
        {
            if(impactSpeed<=2 || IsTotaled) return;
            float energy=(impactSpeed-2)*Mathf.Clamp(massFactor,.2f,4f);
            float front=localPoint.z>0?1.25f:.8f;
            bodyHealth=Mathf.Clamp(bodyHealth-energy*bodyScale*front,0,100);
            engineHealth=Mathf.Clamp(engineHealth-energy*engineScale*(localPoint.z>.2f?.7f:.25f),0,100);
            Publish();
        }
        public void DamageTires(float amount)
        {
            if(amount<=0 || IsTotaled) return;
            tireHealth=Mathf.Clamp(tireHealth-amount*tireScale,0,100); Publish();
        }
        public bool Repair(float engine,float body,float tires)
        {
            if(engine<0 || body<0 || tires<0) return false;
            bool revived=IsTotaled;
            engineHealth=Mathf.Clamp(engineHealth+engine,0,100);
            bodyHealth=Mathf.Clamp(bodyHealth+body,0,100);
            tireHealth=Mathf.Clamp(tireHealth+tires,0,100);
            Publish(); return revived && !IsTotaled;
        }
        public VehicleDamageSnapshot Capture()=>new VehicleDamageSnapshot { engine=engineHealth,body=bodyHealth,tires=tireHealth,totaled=IsTotaled };
        public void Restore(VehicleDamageSnapshot s)
        {
            engineHealth=Mathf.Clamp(s.engine,0,100); bodyHealth=Mathf.Clamp(s.body,0,100);
            tireHealth=Mathf.Clamp(s.tires,0,100); Publish();
        }
        private void Publish()
        {
            var s=Capture(); Changed?.Invoke(s); if(s.totaled) Totaled?.Invoke();
        }
    }
}