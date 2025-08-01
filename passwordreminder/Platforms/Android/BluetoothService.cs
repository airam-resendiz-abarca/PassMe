using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.Bluetooth;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Java.Util;

namespace passwordreminder.Platforms.Android 
{
    public class BluetoothService : IBluetoothService
    {
        private static readonly UUID UUIDSerialPort = UUID.FromString("00001101-0000-1000-8000-00805F9B34FB");
        private BluetoothSocket socket;


        public bool ConnectToDevice(string deviceName)
        {
            BluetothPermissioncs.RequestBluetoothPermissions();

            BluetoothAdapter bluetoothAdapter = BluetoothAdapter.DefaultAdapter;

            bool status = false;



            if (bluetoothAdapter == null)
            {
                Console.WriteLine("Bluetooth no está disponible en este dispositivo.");
                return status;
            }

            if (!bluetoothAdapter.IsEnabled)
            {
                Console.WriteLine("Bluetooth está apagado. Actívelo primero.");
                return status;
            }

            // Buscar el dispositivo emparejado con el nombre dado
            BluetoothDevice device = bluetoothAdapter.BondedDevices.FirstOrDefault(d => d.Name == deviceName);


            if (device == null)
            {
                Console.WriteLine($"No se encontró el dispositivo {deviceName}.");
                return status;
            }
            
            socket = device.CreateRfcommSocketToServiceRecord(UUIDSerialPort);

            try
            {
                // Crear socket de comunicación
                socket.Connect();
                return !status;

            }catch (Exception ex)
            {
                Console.WriteLine($"Error al conectar con {deviceName}: {ex.Message}");
                return status;
            }
        }

        public bool DisconnectToDevice()
        {
            if (socket is not null)
            {
                try
                {

                    socket.Close();
                    Console.WriteLine("Conexión cerrada correctamente.");

                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al cerrar el socket: {ex.Message}");
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool SendMessage(string message)
        {
            if (!socket.IsConnected)
            {
                Console.WriteLine("Conecte el dispoditivo");
                return false;
            }

            try { 
                    
                byte[] buffer = Encoding.ASCII.GetBytes(message);
                    
                socket.OutputStream.Write(buffer, 0, buffer.Length);
                socket.OutputStream.Flush();

                Console.WriteLine("Mensaje enviado correctamente.");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error mensaje no enviado: {ex.Message}");
                return false;
            }
            

        }
    }
}
