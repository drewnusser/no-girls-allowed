#if UNITY_ANDROID || UNITY_IPHONE || UNITY_STANDALONE_OSX || UNITY_TVOS
// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("vE5Pz+yu+o63RvzmjXc8tloJX0VTHg9k0mDoHWoSd3wZHk2zbdlaPKvRKzHjy8dTMuhQ5RdYnSyrPyX590hAVhDT6s7UWOc5+GNeBiLRd9aP6t9zEwJccZigiu6qZbIX+PmnwUrspJCG0wRRUc2AgMWprhGPlLttuOX/47rWHm9qCV0FgW9z/md7RCFVnBSpKuhpyHUcQ/9PmdTwi0kBYD2PDC89AAsEJ4tFi/oADAwMCA0ORpXdENowBRaDpNIuTX2pTkRIrO0VHCrGZ/mUYb9aEZLZjKacXXnHMzoEmSghZJB4S949NNyMzI1A0v5SjwwCDT2PDAcPjwwMDa0w7U2j6prPvlQD+uYC3q5t4sjRQNAwKh99rh44PilqEkkJwg8ODA0M");
        private static int[] order = new int[] { 12,8,11,3,11,9,6,11,12,9,11,13,12,13,14 };
        private static int key = 13;

        public static byte[] Data() {
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
#endif
