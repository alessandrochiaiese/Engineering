using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management.EnterpriseResourcePlanning
{
    struct Message
    {
        string from;
        string to;
        string message;
    }
    class Comunicaizoni
    {
        Stack<Message> in_arrivo;
        List<List<Message>> channels;
    }
}
