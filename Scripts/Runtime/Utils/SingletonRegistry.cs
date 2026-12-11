using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace BrunoMikoski.ServicesLocation
{
    #if UNITY_6000_5_OR_NEWER
    [NoAutoStaticsCleanup]
    #endif
    internal static class SingletonRegistry
    {
        private static readonly List<Action> ResetCallbacks = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAll()
        {
            for (int i = 0; i < ResetCallbacks.Count; i++)
                ResetCallbacks[i].Invoke();
        }

        internal static void RegisterResetCallback(Action callback)
        {
            ResetCallbacks.Add(callback);
        }
    }
}
