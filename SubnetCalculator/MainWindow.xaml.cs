using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;


namespace SubnetCalculatorGUI
{

    public class Cbx
    {
        private UInt16 _num=420;
        public string Text => $"/{_num} \t {(1u << (32 - (int)_num) )-2} IPs";
        public UInt16 Value { get => _num;
            set => _num = (UInt16)value;
        }
 
        public override string ToString()
        {
            return "/" + _num.ToString(); 
        }
    }





    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly bool _isInitialized = false;
        private readonly SubnetCalculator.SubnetCalculator _calc = new SubnetCalculator.SubnetCalculator();

        public MainWindow()
        {
            InitializeComponent();
            _isInitialized = true;
 
            // Change all input to default values from calc.
            Ip.Text = _calc.Ip;
            Prefix.Text = _calc.Prefix.ToString();
            PrefixSlider.Value = (double) _calc.Prefix;

            // Refresh display with updated values.
            Refresh();
        }

  
        // Refresh display with updated values.
        private void Refresh()
        {
            if (_isInitialized)
            { 
                TxtbxNetworkId.Text = _calc.NetworkId;
                TxtbxBroadcast.Text = _calc.BroadCast;

                TxtbxFirstIp.Text   = _calc.FirstIp;
                TxtbxLastIp.Text    = _calc.LastIp;

                TxtbxSubnet.Text    = _calc.SubnetMask;
                TxtbxWildcard.Text  = _calc.WildcardMask;
                TxtbxHosts.Text     = _calc.Hosts;
            }
            
        }


        // Give changed subnet mask to calc and refresh displayed information.
        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            //Prevent prefix from being changed while selected
            if (!Prefix.IsSelectionActive)
            {
                var slider = sender as Slider;
                _calc.Prefix = (ushort) slider.Value;
                Prefix.Text = _calc.Prefix.ToString();
                this.Refresh();
            }
        }


        private void InputChanged(object sender, TextChangedEventArgs e)
        {
            if(sender is TextBox { Name: "IP" })
            {
                _calc.Ip = Ip.Text;
                if (_calc.Ip == Ip.Text)
                {
                    Ip.BorderBrush = System.Windows.Media.Brushes.Green;
                }
                else
                {
                    Ip.BorderBrush = System.Windows.Media.Brushes.Red;
                }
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
            Refresh();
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
