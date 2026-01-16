using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.Appium;
using ImageMagick;
using Syncfusion.UITestHelpers.NUnit;

namespace Syncfusion.UITestHelpers.Screenshot
{
    public class MacScreenshotLicenseHelper : ScreenshotHelperLicenseBase
    {
        public MacScreenshotLicenseHelper(IApp app) : base(app, TestDevice.Mac) { }

        protected override byte[] TakeScreenshotInternal()
        {
            Thread.Sleep(500);

            var screenshot = _app.Screenshot() ?? throw new InvalidOperationException("Screenshot failed");

            //App.EnterFullScreen();
            //app.ExitFullScreen();
            Thread.Sleep(500);

            return screenshot;
        }
         }
}
