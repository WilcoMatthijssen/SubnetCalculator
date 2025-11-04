using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace SubnetCalculator
{
    public sealed class Calculator: INotifyPropertyChanged
    {
        private string _ip = "";

        private bool _ipIsValid = false;
        
        // Prefix
        private int _prefix = 24;

        private UInt32 _subnetMask;
        private UInt32 _wildcardMask;

        private UInt32 _firstIp;
        private UInt32 _lastIp;

        private UInt32 _networkId;
        private UInt32 _broadcast;

        private UInt32 _hosts;

        public Calculator() { Calculate(); }
        public string Ip
        {
            // get => IpToString(_ip);
            get => _ip;
            set
            {
                if (SetProperty(ref _ip, value))
                {
                    Calculate();
                }
            }
        }

        public int Prefix
        {
            get => _prefix;
            set
            {
                if (SetProperty(ref _prefix, value))
                {
                    Calculate();
                }
            }
        }


        private void Calculate()
        {
            _ipIsValid = System.Net.IPAddress.TryParse(_ip, out var newIp);
            if (!_ipIsValid)
            {
                OnPropertyChangedAll();
                return;
            }
            
            UInt32 ip = IpAsUInt32(newIp);
            if (_prefix <= 0 || _prefix > 30) return;

            IpAsUInt32(newIp);
            
            
            //prefix stuff
            _subnetMask = UInt32.MaxValue << (32 - _prefix);
            _wildcardMask = ~_subnetMask;

            //ip range
            _networkId = ip & _subnetMask;
            _broadcast = _networkId | _wildcardMask;

            //ip range
            _firstIp = _networkId + 1;
            _lastIp = _broadcast - 1;

            _hosts = _wildcardMask -1;

            OnPropertyChangedAll();
        }

        private void OnPropertyChangedAll()
        {
            OnPropertyChanged(nameof(FirstIp));
            OnPropertyChanged(nameof(LastIp));
            OnPropertyChanged(nameof(NetworkId));
            OnPropertyChanged(nameof(BroadCast));
            OnPropertyChanged(nameof(WildcardMask));
            OnPropertyChanged(nameof(SubnetMask));
            OnPropertyChanged(nameof(Hosts));
        }


        private string IpToString(UInt32 ip)
        {
            byte[] bytes = BitConverter.GetBytes(ip);

            // flip little-endian to big-endian(network order)
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            return new System.Net.IPAddress(bytes).ToString();
        }

        private UInt32 IpAsUInt32(System.Net.IPAddress ipaddr)
        {
            byte[] bytes = ipaddr.GetAddressBytes();

            // flip big-endian(network order) to little-endian
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            return BitConverter.ToUInt32(bytes, 0);
        }


        public string FirstIp => _ipIsValid ? IpToString(_firstIp) : string.Empty;
        
        public string LastIp => _ipIsValid ? IpToString(_lastIp) : string.Empty;

        public string NetworkId => _ipIsValid ? IpToString(_networkId) : string.Empty;

        public string BroadCast => _ipIsValid ? IpToString(_broadcast) : string.Empty;

        public string WildcardMask => _ipIsValid ? IpToString(_wildcardMask) : string.Empty;

        public string SubnetMask => _ipIsValid ? IpToString(_subnetMask) : string.Empty;

        public string Hosts => _ipIsValid ? _hosts.ToString() : string.Empty;
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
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
    
}
