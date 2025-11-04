using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SubnetCalculator;

public partial class Ipv4TextBox : UserControl, INotifyPropertyChanged
{
    public Ipv4TextBox()
    {
        InitializeComponent();
    }

    private void Octet_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        Regex regex = new Regex("[^0-9.]+");
        bool handled = regex.IsMatch(e.Text);

        TextBox? textBox = sender as TextBox;
        if (textBox is null)
        {
            return;
        }

        string newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);
        if (!handled && int.TryParse(newText, out int value))
        {
            handled = value > 255;
            if (handled)
            {
                MoveToNextOctet(textBox);
            }
        }

        e.Handled = handled;
    }

    private void CopyPastePreviewKeyDown(object sender, KeyEventArgs e)
    {
        TextBox? textBox = sender as TextBox;

        if (textBox is null)
        {
            return;
        }

        if (e.Key == Key.C && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            if (textBox.SelectionLength > 0)
            {
                Clipboard.SetText(textBox.SelectedText);
            }
            else
            {
                Clipboard.SetText($"{Octet1.Text}.{Octet2.Text}.{Octet3.Text}.{Octet4.Text}");
            }


            e.Handled = true;
        }

        if (e.Key == Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            string text = Clipboard.GetText();
            bool parsed = TryParseIPv4(text, out byte[] octets);
            if (parsed)
            {
                Octet1.Text = octets[0].ToString();
                Octet2.Text = octets[1].ToString();
                Octet3.Text = octets[2].ToString();
                Octet4.Text = octets[3].ToString();
                e.Handled = true;
            }
        }

        if (e.Key == Key.Left && textBox.CaretIndex == 0)
        {
            MoveToPreviousOctet(textBox);
            e.Handled = true;
        }

        if (e.Key == Key.Back && textBox.CaretIndex == 0)
        {
            MoveToPreviousOctet(textBox);
        }

        if (e.Key == Key.Delete && textBox.CaretIndex == textBox.Text.Length)
        {
            MoveToNextOctet(textBox);
        }

        if (e.Key == Key.Right && textBox.CaretIndex == textBox.Text.Length)
        {
            MoveToNextOctet(textBox);
            e.Handled = true;
        }
    }

    public static bool TryParseIPv4(string input, out byte[] octets)
    {
        octets = null;

        // Try to parse the string as an IP address
        if (IPAddress.TryParse(input, out IPAddress? ip))
        {
            // Check if it's an IPv4 address
            if (ip?.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                // Convert the IP address to a byte array (IPv4 should have exactly 4 octets)
                octets = ip.GetAddressBytes();
                return true;
            }
        }

        return false;
    }


    private IPAddress _address;
    public IPAddress Address { get => _address; set => SetProperty(ref _address, value); }

    private void Octet_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox currentTextBox)
        {
            return;
        }

        // Validate the octet value (optional)
        if (int.TryParse(currentTextBox.Text, out int value))
        {
            if (value < 0 || value > 255)
            {
                // ValidationMessage.Text = "Octet values must be between 0 and 255.";
            }
            else
            {
                // ValidationMessage. = "";
            }
        }

        // Move to the next octet if the length of the current one is 3
        if (currentTextBox.Text.Length == 3)
        {
            MoveToNextOctet(currentTextBox);
        }

        bool parsed = IPAddress.TryParse($"{Octet1.Text}.{Octet2.Text}.{Octet3.Text}.{Octet4.Text}", out IPAddress? ip);
        if (parsed || ip is not null)
        {
            Address = ip;
        }
    }

    public override string ToString()
    {
        return $"{Octet1.Text}.{Octet2.Text}.{Octet3.Text}.{Octet4.Text}";
    }

    private void MoveToNextOctet(TextBox currentTextBox)
    {
        if (currentTextBox == Octet1) Octet2.Focus();
        else if (currentTextBox == Octet2) Octet3.Focus();
        else if (currentTextBox == Octet3) Octet4.Focus();
        // else if (currentTextBox == Octet4) // Final octet, don't move further
        // {
        //     Octet4.SelectAll(); // Optionally select the text for easy editing
        // }
    }

    
    private void MoveToPreviousOctet(TextBox currentTextBox)
    {
        if (currentTextBox == Octet4)
        {
            Octet3.CaretIndex = Octet3.Text.Length;
            Octet3.Focus();
        }
        else if (currentTextBox == Octet3)
        {
            Octet2.CaretIndex = Octet2.Text.Length;
            Octet2.Focus();
        }
        else if (currentTextBox == Octet2)
        {
            Octet1.CaretIndex = Octet1.Text.Length;
            Octet1.Focus();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}