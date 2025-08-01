using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android;
using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;

namespace passwordreminder.Platforms.Android
{
    public class BluetothPermissioncs 
    {

        const int BluetoothRequestCode = 1001;

        public static bool HasBluetoothPermissions()
        {
            if (Build.VERSION.SdkInt < BuildVersionCodes.S) return true; // No se necesitan permisos adicionales antes de Android 12

            return ContextCompat.CheckSelfPermission(Platform.CurrentActivity, Manifest.Permission.BluetoothScan) == Permission.Granted &&
                   ContextCompat.CheckSelfPermission(Platform.CurrentActivity, Manifest.Permission.BluetoothConnect) == Permission.Granted;
        }

        public static void RequestBluetoothPermissions()
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.S)
            {
                ActivityCompat.RequestPermissions(Platform.CurrentActivity, new[]
                {
                Manifest.Permission.BluetoothAdmin,
                Manifest.Permission.BluetoothScan,
                Manifest.Permission.BluetoothConnect,
                Manifest.Permission.Bluetooth,
                Manifest.Permission.AccessCoarseLocation,
                Manifest.Permission.AccessFineLocation
            }, BluetoothRequestCode);
            }
        }
    }
}
