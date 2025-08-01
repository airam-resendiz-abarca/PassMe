using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace passwordreminder
{
    public interface IBluetoothService
    {
        bool SendMessage(string message);

        bool ConnectToDevice(string deviceName);

        bool DisconnectToDevice();
    }
}
