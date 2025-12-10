using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FACTOVA_WorldClock.Services;

namespace FACTOVA_WorldClock
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            SettingsManager.Instance.LoadSettings();
            
            SettingsControl.SettingsChanged += SettingsControl_SettingsChanged;
        }

        private void SettingsControl_SettingsChanged(object? sender, System.EventArgs e)
        {
            AnalogClock.RefreshClocks();
            DigitalClock.RefreshClocks();
        }

        protected override void OnClosed(System.EventArgs e)
        {
            base.OnClosed(e);
            SettingsManager.Instance.SaveSettings();
        }
    }
}