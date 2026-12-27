using System;
using UnityEngine;

namespace InfiniteCity.World
{
    /// <summary>Persistent checkpoint selection and safe respawn placement.</summary>
    public sealed class CheckpointService : MonoBehaviour
    {
        private const string CheckpointKey = "InfiniteCity.Checkpoint.";
        [SerializeField] private string profile = "default";
        [SerializeField] private Transform fallbackSpawn;
        public Vector3 LastPosition { get; private set; }
        public Quaternion LastRotation { get; private set; }
        public bool HasCheckpoint { get; private set; }
        public event Action<Vector3> CheckpointChanged;

        private void Awake() { Load(); }
        public void SetCheckpoint(Transform checkpoint)
        {
            if (!checkpoint) return;
            LastPosition = checkpoint.position;
            LastRotation = checkpoint.rotation;
            HasCheckpoint = true;
            PlayerPrefs.SetFloat(Key("x"), LastPosition.x);
            PlayerPrefs.SetFloat(Key("y"), LastPosition.y);
            PlayerPrefs.SetFloat(Key("z"), LastPosition.z);
            PlayerPrefs.SetFloat(Key("rx"), LastRotation.eulerAngles.x);
            PlayerPrefs.SetFloat(Key("ry"), LastRotation.eulerAngles.y);
            PlayerPrefs.SetFloat(Key("rz"), LastRotation.eulerAngles.z);
            PlayerPrefs.SetInt(Key("valid"), 1);
            PlayerPrefs.Save();
            CheckpointChanged?.Invoke(LastPosition);
        }
        public void Respawn(Transform actor)
        {
            if (!actor) return;
            if (!HasCheckpoint && fallbackSpawn) { actor.SetPositionAndRotation(fallbackSpawn.position, fallbackSpawn.rotation); return; }
            if (HasCheckpoint) actor.SetPositionAndRotation(LastPosition, LastRotation);
        }
        private void Load()
        {
            if (PlayerPrefs.GetInt(Key("valid"), 0) == 0) return;
            LastPosition = new Vector3(PlayerPrefs.GetFloat(Key("x")), PlayerPrefs.GetFloat(Key("y")), PlayerPrefs.GetFloat(Key("z")));
            LastRotation = Quaternion.Euler(PlayerPrefs.GetFloat(Key("rx")), PlayerPrefs.GetFloat(Key("ry")), PlayerPrefs.GetFloat(Key("rz")));
            HasCheckpoint = true;
        }
        private string Key(string suffix) => CheckpointKey + profile + "." + suffix;
    }
}