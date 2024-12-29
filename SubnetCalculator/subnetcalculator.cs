using System.Text.RegularExpressions;

namespace SubnetCalculator
{
    public class Ipv4 : IFormattable
    {
        
        public uint Value { get; set; }
        public string Text { get => Value.ToString();
            set => Value = FromString(value);
        }
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            byte[] bytes = BitConverter.GetBytes(Value);

            // flip little-endian to big-endian(network order)
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            return new System.Net.IPAddress(bytes).ToString();

        }
        
        private static uint FromString(string value)
        {
            string pattern = @"^((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])\.){3}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])$";
            Match match = Regex.Match(value, pattern);

            if (match.Success)
            {
                string[] octets = value.Split('.');
                uint ipAsUint = (uint.Parse(octets[0]) << 24) |
                                (uint.Parse(octets[1]) << 16) |
                                (uint.Parse(octets[2]) << 8) |
                                uint.Parse(octets[3]);
                return ipAsUint;
            }

            throw new FormatException();
        }
    }
    
    
    internal class SubnetCalculator
    {
        //Decimal for 192.168.0.1
        private UInt32 _ip = 3232235521;
        // Prefix
        private UInt16 _prefix = 24;

        private UInt32 _subnetMask;
        private UInt32 _wildcardMask;

        private UInt32 _firstIp;
        private UInt32 _lastIp;

        private UInt32 _networkId;
        private UInt32 _broadcast;

        private UInt32 _hosts;

        public SubnetCalculator() { Calculate(); }
        public string Ip
        {
            get => IpToString(_ip);
            set {
                // Check if string be converted to ip
                System.Net.IPAddress newIp;
                if (System.Net.IPAddress.TryParse(value, out newIp)){
                    _ip = IpAsUInt32(newIp);

                    Calculate();
                };
                

            }
        }

        public UInt16 Prefix
        {
            get => _prefix;
            set
            {
                if (value > 0 && value <= 30)
                {
                    _prefix = value;
 
                    Calculate();
                }
            }
        }


        public void Calculate()
        {
            //prefix stuff
            _subnetMask = UInt32.MaxValue << (32 - _prefix);
            _wildcardMask = ~_subnetMask;

            //ip range
            _networkId = _ip & _subnetMask;
            _broadcast = _networkId | _wildcardMask;

            //ip range
            _firstIp = _networkId + 1;
            _lastIp = _broadcast - 1;

            _hosts = _wildcardMask -1;

       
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


        public string FirstIp => IpToString(_firstIp);

        public string LastIp => IpToString(_lastIp);

        public string NetworkId => IpToString(_networkId);

        public string BroadCast => IpToString(_broadcast);

        public string WildcardMask => IpToString(_wildcardMask);

        public string SubnetMask => IpToString(_subnetMask);

        public string Hosts => _hosts.ToString();
    }
    
}
