using System.Text;
using NUnit.Framework;

namespace BSLib
{
    /// <summary>
    /// Registers the code pages encoding provider for the whole test assembly.
    /// Consumers of BSLib on .NET Core / .NET 8 must do the same before using
    /// ZipStorer (its default encoding is CP866/CP437) or CSVReader encodings.
    /// GEDKeeper, for example, registers the provider at app startup.
    /// </summary>
    [SetUpFixture]
    public class TestSetup
    {
        [OneTimeSetUp]
        public void RegisterEncodingProvider()
        {
#if !NET48
            // .NET Framework has built-in code page support; on .NET Core / .NET 8
            // the provider must be registered explicitly.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        }
    }
}
