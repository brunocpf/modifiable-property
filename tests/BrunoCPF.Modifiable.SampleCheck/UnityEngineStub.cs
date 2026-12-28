// Minimal stand-ins for the UnityEngine APIs the sample uses, so it can be compiled
// outside Unity. Extend this only when a sample needs another engine type.
namespace UnityEngine
{
    public class MonoBehaviour
    {
    }

    public static class Debug
    {
        public static void Log(object message)
        {
        }
    }
}
