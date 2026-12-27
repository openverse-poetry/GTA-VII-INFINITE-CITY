using System.Collections;
using UnityEngine;
using System;
using GTA7.Economy;
using InfiniteCity.World;
using InfiniteCity.Police;
using InfiniteCity.Combat;
using InfiniteCity.Interaction;

namespace InfiniteCity.Generated
{
    public sealed class WorldObjectPool : MonoBehaviour { [SerializeField] GameObject prefab; [SerializeField,Min(1)] int initial=8; readonly System.Collections.Generic.Queue<GameObject> pool=new(); void Awake(){for(int i=0;i<initial;i++)Create();} GameObject Create(){var o=Instantiate(prefab,transform);o.SetActive(false);pool.Enqueue(o);return o;} public GameObject Rent(Vector3 p,Quaternion q){if(!prefab)return null;var o=pool.Count>0?pool.Dequeue():Create();o.transform.SetPositionAndRotation(p,q);o.SetActive(true);return o;} public void Return(GameObject o){if(!o)return;o.SetActive(false);o.transform.SetParent(transform);pool.Enqueue(o);} }
}
