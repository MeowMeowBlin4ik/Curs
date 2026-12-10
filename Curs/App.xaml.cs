using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Curs
{
    public partial class App : Application
    {
        public App()
        {
            RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;

            InitializeComponent();
        }
    }
}