using UnityEngine;

namespace Recreo.Core
{
    public static class References
    {
        /// Logs every unassigned Inspector reference and returns true only when all are assigned.
        public static bool AllAssigned(Object owner, params (string name, Object value)[] references)
        {
            var allAssigned = true;
            foreach (var (name, value) in references)
            {
                if (value != null) continue;

                Debug.LogError($"{owner.name}: '{name}' is not assigned in the Inspector.", owner);
                allAssigned = false;
            }
            return allAssigned;
        }

        /// Same check for arrays: the array must be non-empty and every element assigned.
        public static bool AllAssigned<T>(Object owner, string name, T[] array) where T : Object
        {
            if (array == null || array.Length == 0)
            {
                Debug.LogError($"{owner.name}: '{name}' is empty.", owner);
                return false;
            }

            for (var i = 0; i < array.Length; i++)
            {
                if (array[i] != null) continue;

                Debug.LogError($"{owner.name}: '{name}[{i}]' is not assigned.", owner);
                return false;
            }
            return true;
        }
    }
}
