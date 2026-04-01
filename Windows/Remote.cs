using System;
using System.Runtime.Remoting;

namespace Windows
{
    class Remote
    {
    }
    public class RemoteTime : MarshalByRefObject
    {
        private string currentTime = "";

        public string getTime()
        {
            currentTime = DateTime.Now.ToShortTimeString();
            return "Remote Server Time : " + currentTime;
        }
    }
    public class Client
    {
        public Client()
        {
            RemotingConfiguration.Configure("Client.exe.config");
            RemoteTime remoteTimeObject = new RemoteTime();
            Console.WriteLine(remoteTimeObject.getTime());
        }
    }
    public class TimeListener
    {
        public TimeListener()
        {
            RemotingConfiguration.Configure("TimeListener.exe.config");
            Console.WriteLine("Listening for requests from the Client! Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
