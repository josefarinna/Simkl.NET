using System.Runtime.CompilerServices;

namespace SimklNET.SourceGeneration
{
    public static class TestInitializer
    {
        [ModuleInitializer]
        public static void Init()
        {
            VerifySourceGenerators.Initialize();
        }
    }
}
