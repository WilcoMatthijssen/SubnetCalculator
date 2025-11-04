using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace SubnetCalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private  Calculator _calc =new ();
        public  Calculator Calc => _calc;

        public MainWindow()
        {
            InitializeComponent();
            
            _calc.Ip = Ipv4TextBox.ToString();
            Ipv4TextBox.PropertyChanged += (sender, args) => _calc.Ip = Ipv4TextBox.ToString();
 
            // Change all input to default values from calc.
            Prefix.Text = _calc.Prefix.ToString();
            PrefixSlider.Value = (double) _calc.Prefix;
        }

        // Give changed subnet mask to calc and refresh displayed information.
        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            //Prevent prefix from being changed while selected
            if (!Prefix.IsSelectionActive)
            {
                if (sender is Slider slider)
                {
                    _calc.Prefix = (ushort)slider.Value;
                }
                Prefix.Text = _calc.Prefix.ToString();
            }
        }


        private void InputChanged(object sender, TextChangedEventArgs e)
        {
            if(sender is TextBox { Name: "IP" })
            {
                // _calc.Ip = Ip.Text;
                // if (_calc.Ip == Ip.Text)
                // {
                //     Ip.BorderBrush = System.Windows.Media.Brushes.Green;
                // }
                // else
                // {
                //     Ip.BorderBrush = System.Windows.Media.Brushes.Red;
                // }
            }
            else
            {
                try 
                {
                    _calc.Prefix = Convert.ToUInt16(Prefix.Text); 
                }
                catch
                {
                    // ignored
                }

                if (_calc.Prefix.ToString() == Prefix.Text)
                {
                    PrefixSlider.Value = _calc.Prefix;
                    Prefix.BorderBrush = System.Windows.Media.Brushes.Green;
                }
                else
                {
                    Prefix.BorderBrush = System.Windows.Media.Brushes.Red;
                }
            }
        }

        // Only allow numbers or dots in text.
        private void InputPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.]+");
            e.Handled = regex.IsMatch(e.Text);
        }


        // Open browser with given hyperlink.
        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Uri.AbsoluteUri);
        }
    }
}
