using System;

namespace DatabaseManagementSystem
{
    internal class MethodInvoker
    {
        private Func<string, string> msg;

        public MethodInvoker(Func<string, string> msg)
        {
            this.msg = msg;
        }
    }
}