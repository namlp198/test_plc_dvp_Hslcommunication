using HslCommunication;
using HslCommunication.ModBus;
using HslCommunication.Profinet.Delta; // For Delta PLC classes
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/* PLC                     Modbus Address
   X0	                       1024
   Y0	                       1280
   M0	                       2048
   T0	                       1536
   C0	                       3584
   D0	                       4096        */

namespace test_plc_dvp_Hslcommunication
{
    public partial class Form1 : Form
    {
        // 1. Initialize the Delta Serial PLC object
        // Replace with your actual COM port, baud rate, etc.
        DeltaSerial plc = new DeltaSerial();

        // 1. Create and configure the Modbus ASCII client
        ModbusAscii busAscii = new ModbusAscii();

        public Form1()
        {
            InitializeComponent();

        }

        private void btnReadBool_Click(object sender, EventArgs e)
        {
            OperateResult<bool> readY0 = plc.ReadBool("1280");
            if (readY0.IsSuccess)
            {
               lbResBool.Text = "Value at Y0: " + readY0.Content;
            }
        }

        private void btnConnectPlc_Click(object sender, EventArgs e)
        {
            
            plc.SerialPortInni("COM8", 9600, 7, StopBits.One, Parity.Even);
            // DVP-SS2 often uses 7 data bits, Even parity, 1 stop bit for ASCII mode.
            // Baud rate should match the PLC setting.

            // --- ADD THIS LINE ---
            plc.Station = 1; // Change 1 to the number you found in WPLSoft
            plc.Series = DeltaSeries.Dvp;

            // 2. Open the connection (optional for serial, but good practice)
            OperateResult connectResult = plc.Open();
            if (!connectResult.IsSuccess)
            {
                //MessageBox.Show("Failed to open serial port: " + connectResult.Message);
                lbStatusPlc.Text = "Failed to open serial port: " + connectResult.Message;
                lbStatusPlc.BackColor = Color.Red;
                return;
            }

            //MessageBox.Show("Serial port opened successfully.");
            lbStatusPlc.Text = "Serial port opened successfully.";
            lbStatusPlc.BackColor = Color.LimeGreen;
        }

        private void btnSetM1_Click(object sender, EventArgs e)
        {
            if(btnSetM1.Text == "Set M1")
            {
                // Set M1 to true (on)
                OperateResult writeY0 = plc.Write("M1", true);
                if (writeY0.IsSuccess)
                {
                    btnSetM1.BackColor = Color.Red;
                    btnSetM1.Text = "Reset M1";
                }
            }
            else
            {
                // Reset M1 to false (off)
                OperateResult writeY0 = plc.Write("M1", false);
                if (writeY0.IsSuccess)
                {
                    btnSetM1.BackColor = Color.LimeGreen;
                    btnSetM1.Text = "Set M1";
                }
            }
        }

        private void btnSetM0_Click(object sender, EventArgs e)
        {
            if (btnSetM0.Text == "Set M0")
            {
                // Set M0 to true (on)
                OperateResult writeY0 = plc.Write("M0", true);
                if (writeY0.IsSuccess)
                {
                    btnSetM0.BackColor = Color.Red;
                    btnSetM0.Text = "Reset M0";
                }
            }
            else
            {
                // Reset M0 to false (off)
                OperateResult writeY0 = plc.Write("M0", false);
                if (writeY0.IsSuccess)
                {
                    btnSetM0.BackColor = Color.LimeGreen;
                    btnSetM0.Text = "Set M0";
                }
            }
        }

        private void btnModbusASCII_Click(object sender, EventArgs e)
        {
            busAscii.SerialPortInni(sp =>
            {
                sp.PortName = "COM8"; // Adjust to your COM port
                sp.BaudRate = 9600;
                sp.DataBits = 7; // Modbus ASCII typically 7
                sp.StopBits = System.IO.Ports.StopBits.One;
                sp.Parity = System.IO.Ports.Parity.Even; // 7E1 is common
            });
            busAscii.Station = 1; // PLC Station Number
            busAscii.AddressStartWithZero = true; // Delta uses 0-based addressing

            // 2. Open connection
            var connectResult = busAscii.Open();

            if (!connectResult.IsSuccess)
            {
                //MessageBox.Show("Failed to open serial port: " + connectResult.Message);
                lbStatusModbusASCII.Text = "Failed to open serial port: " + connectResult.Message;
                lbStatusModbusASCII.BackColor = Color.Red;
                return;
            }

            //MessageBox.Show("Serial port opened successfully.");
            lbStatusModbusASCII.Text = "Serial port opened successfully.";
            lbStatusModbusASCII.BackColor = Color.LimeGreen;
        }

        private void btnModbusASCIISetM0_Click(object sender, EventArgs e)
        {
            if (btnModbusASCIISetM0.Text == "Set M0")
            {
                // Set M0 to true (on)
                OperateResult setM0 = busAscii.Write("2048", true);
                if (setM0.IsSuccess)
                {
                    btnModbusASCIISetM0.BackColor = Color.Red;
                    btnModbusASCIISetM0.Text = "Reset M0";
                }
            }
            else
            {
                // Reset M0 to false (off)
                OperateResult resetM0 = busAscii.Write("2048", false);
                if (resetM0.IsSuccess)
                {
                    btnModbusASCIISetM0.BackColor = Color.LimeGreen;
                    btnModbusASCIISetM0.Text = "Set M0";
                }
            }
        }

        private void btnModbusASCIISetM1_Click(object sender, EventArgs e)
        {
            if (btnModbusASCIISetM1.Text == "Set M1")
            {
                // Set M1 to true (on)
                OperateResult setM1 = busAscii.Write("2049", true);
                if (setM1.IsSuccess)
                {
                    btnModbusASCIISetM1.BackColor = Color.Red;
                    btnModbusASCIISetM1.Text = "Reset M1";
                }
            }
            else
            {
                // Reset M1 to false (off)
                OperateResult resetM1 = busAscii.Write("2049", false);
                if (resetM1.IsSuccess)
                {
                    btnModbusASCIISetM1.BackColor = Color.LimeGreen;
                    btnModbusASCIISetM1.Text = "Set M1";
                }
            }
        }

        private void btnReadY0_Click(object sender, EventArgs e)
        {
            OperateResult<bool> readY0 = busAscii.ReadBool("1280");
            if (readY0.IsSuccess)
            {
                lbStatusY0.Text = "Value at Y0: " + readY0.Content;
            }
        }
    }
}
