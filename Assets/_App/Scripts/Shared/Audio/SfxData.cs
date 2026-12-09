using System;
using UnityEngine;

namespace AncientLoot.Shared
{
    [Serializable]
    public class SfxData
    {
        public bool IsValid => AudioClip != null;
        
        [field: SerializeField] public AudioClip AudioClip { get; private set; }
        [field: SerializeField] public bool IsFrequent { get; private set; } = false;
        
        [field: SerializeField] public bool IsLoop { get; private set; } = false;
        
        [field: SerializeField, Range(0f, 1f)] public float VolumeScale { get; private set; } = 1f;
        
        [field: SerializeField, Range(0f, 1f)] public float SpacialBlend { get; private set; } = 1f;

        [field: SerializeField, Min(0f)] public float MinDistance { get; private set; } = 0f;
        
        [field: SerializeField, Min(0f)] public float MaxDistance { get; private set; } = 13f;
        
        [field: SerializeField] public AudioRolloffMode RolloffMode { get; private set; } = AudioRolloffMode.Linear;
        
        [field: SerializeField, Min(0)] public float Pitch { get; private set; } = 1f;
        
        [field: SerializeField] public bool PitchShift { get; private set; } = true;
        
        [field: SerializeField] public float MinPitchShift { get; private set; } = -0.1f;
        
        [field: SerializeField] public float MaxPitchShift { get; private set; } = 0.1f;
        
        [field: SerializeField] public bool IsPausable { get; private set; } = true;

        /// <summary>
        /// If set to true: only AudioClip and VolumeScale will be used; 
        /// plays AudioClip on singleton SfxSource with it`s common settings;
        /// clip can not be cancelled.
        /// TIP: use in UI.
        /// </summary>
        [field: SerializeField] public bool IsSingleton { get; private set; } = false;
    }
}