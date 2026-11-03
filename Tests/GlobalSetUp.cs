using System.Text;

using NUnit.Framework;

// Assembly-wide setup (no namespace): mirrors MailHostExtensions.AddMailServices,
// which registers legacy code pages (koi8-r, windows-1251, ...) used by message parsing.
[SetUpFixture]
public class GlobalSetUp
{
    [OneTimeSetUp]
    public void RegisterEncodings()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }
}
