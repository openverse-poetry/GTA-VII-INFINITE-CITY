using UnityEngine;
using UnityEngine.UI;
using GTA7.Economy;
using InfiniteCity.Police;

namespace GTA7.UI
{
    /// <summary>Minimal runtime HUD built from legacy OnGUI to keep the prototype asset-free.</summary>
    public sealed class RuntimeHUD : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private WantedDirector wanted;
        [SerializeField] private string districtName="INFINITE CITY";
        private GUIStyle title,body;
        private void Awake()
        {
            if(wallet==null) wallet=FindObjectOfType<Wallet>();
            if(wanted==null) wanted=FindObjectOfType<WantedDirector>();
        }
        private void OnGUI()
        {
            if(title==null) {
                title=new GUIStyle(GUI.skin.label) { fontSize=20,fontStyle=FontStyle.Bold };
                title.normal.textColor=Color.white;
                body=new GUIStyle(GUI.skin.label) { fontSize=15 };
                body.normal.textColor=Color.white;
            }
            GUI.color=new Color(0,0,0,.62f);
            GUI.Box(new Rect(18,18,245,104),GUIContent.none);
            GUI.color=Color.white;
            GUI.Label(new Rect(32,26,220,28),districtName,title);
            GUI.Label(new Rect(32,58,220,22),"CASH  $"+(wallet!=null?wallet.Balance:0),body);
            int stars=wanted!=null?wanted.WantedLevel:0;
            GUI.Label(new Rect(32,82,220,22),"WANTED  "+new string('★',stars)+new string('☆',5-stars),body);
            GUI.Label(new Rect(18,Screen.height-36,600,24),"WASD move  |  SHIFT sprint  |  SPACE jump  |  E interact  |  ESC unlock mouse",body);
            if(Event.current.type==EventType.KeyDown && Event.current.keyCode==KeyCode.Escape)
                Cursor.lockState=CursorLockMode.None;
            if(Cursor.lockState==CursorLockMode.None && GUI.Button(new Rect(Screen.width-125,18,105,30),"Resume"))
                Cursor.lockState=CursorLockMode.Locked;
        }
    }
}