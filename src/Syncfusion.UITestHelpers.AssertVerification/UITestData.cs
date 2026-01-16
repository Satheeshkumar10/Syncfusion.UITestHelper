using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;

namespace Syncfusion.UITestHelpers.AssertVerification
{
    public  abstract class UITestData : UITestBase
    {
        public UITestData(TestDevice testDevice) : base(testDevice)
        {
        }

        [OneTimeTearDown]
        public void OneTimeTearDownmethod()
        {
            AssertReportBridge.GenerateAssertReport();
        }
        
    }

}
