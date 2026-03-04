using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCS_client
{
    internal class AuthRequest
    {
        public string UserId { get; set; }     // Twój Hash SHA-256
        public string ServerId { get; set; }   // Hash Serwera, z którym chcesz się połączyć
        public string Timestamp { get; set; }
    }
}
