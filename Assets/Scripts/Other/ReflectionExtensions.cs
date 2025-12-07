using System.Reflection;

namespace Editor
{
    public static class ReflectionExtensions
    {
        public static void CallMethodSafely(object target, string methodName, object[] parameters)
        {
            // 1. Check if target is null
            if (target == null)
            {
                return;
            }

            // 2. Get the method info
            MethodInfo method = target.GetType().GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
            );

            // 3. Check if method exists
            if (method == null)
            {
                return;
            }

            // 4. Invoke the method
            try
            {
                object result = method.Invoke(target, parameters);
                // Do something with result if needed
            }
            catch (TargetInvocationException ex)
            {
                // Handle exceptions thrown by the invoked method
                throw ex.InnerException ?? ex;
            }
        }
    }
}