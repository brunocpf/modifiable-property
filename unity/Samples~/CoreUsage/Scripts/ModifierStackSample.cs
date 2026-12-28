using BrunoCPF.Modifiable.Common.Properties;
using BrunoCPF.Modifiable.Core;
using UnityEngine;

namespace BrunoCPF.Modifiable.Samples
{
    /// <summary>Modifiers and filters as plain data, using only BrunoCPF.Modifiable.Core (no R3).</summary>
    public class ModifierStackSample : MonoBehaviour
    {
        private void Start()
        {
            var modifiers = new[]
            {
                new Modifier<string>(ModifierOperation.Add, 10, Source: "sword"),
                new Modifier<string>(ModifierOperation.Multiply, 1.2, Priority: 1, Source: "boost"),
            };

            int strength = ModifierStack.Evaluate(40, modifiers);
            Debug.Log($"Strength: {strength}"); // (40 + 10) x 1.2 = 60

            var filters = new[]
            {
                new DeltaFilter<string>(DeltaOperation.Scale, 0.5, DeltaDirection.Decrease, Source: "guard"),
            };

            DeltaResult<int, string> hit = DeltaPipeline.Apply(100, -40, filters, new ValueBounds<int>(0, 100));
            Debug.Log($"HP after a guarded hit: {hit.After}"); // 100 - 20 = 80
        }
    }
}
