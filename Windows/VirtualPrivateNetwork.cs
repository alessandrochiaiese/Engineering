using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntelligencBook.Window
{
    class VirtualPrivateNetwork
    {
        private static string FolderPath => string.Concat(Directory.GetCurrentDirectory(),
           "\\VPN");
        string Host { get; set; }
        string Username { get; set; }
        string Password { get; set; }
        public VirtualPrivateNetwork()
        {
            Host = null;
            Username = null;
            Password = null;
        }
        public VirtualPrivateNetwork(string host, string user, string pass)
        {
            Host = host;
            Username = user;
            Password = pass;
        }
        private void Connect()
        {
            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);

            var sb = new StringBuilder();
            sb.AppendLine("[VPN]");
            sb.AppendLine("MEDIA=rastapi");
            sb.AppendLine("Port=VPN2-0");
            sb.AppendLine("Device=WAN Miniport (IKEv2)");
            sb.AppendLine("DEVICE=vpn");
            sb.AppendLine("PhoneNumber=" + Host);

            File.WriteAllText(FolderPath + "\\VpnConnection.pbk", sb.ToString());

            sb = new StringBuilder();
            sb.AppendLine("rasdial \"VPN\" " + Username + " " + Password + " /phonebook:\"" + FolderPath +
                          "\\VpnConnection.pbk\"");

            File.WriteAllText(FolderPath + "\\VpnConnection.bat", sb.ToString());

            var newProcess = new Process
            {
                StartInfo =
                {
                    FileName = FolderPath + "\\VpnConnection.bat",
                    WindowStyle = ProcessWindowStyle.Normal
                }
            };

            newProcess.Start();
            newProcess.WaitForExit();
            //Connect.Enabled = false;
            //Disconnect.Enabled = true;
        }

        private void Disconnect()
        {
            File.WriteAllText(FolderPath + "\\VpnDisconnect.bat", "rasdial /d");

            var newProcess = new Process
            {
                StartInfo =
                {
                    FileName = FolderPath + "\\VpnDisconnect.bat",
                    WindowStyle = ProcessWindowStyle.Normal
                }
            };

            newProcess.Start();
            newProcess.WaitForExit();
            //btnConnect.Enabled = true;
            //btnDisconnect.Enabled = false;
        }

    }

}
