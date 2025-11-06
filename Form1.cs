using log4net;
using log4net.Core;
using log4net.Repository.Hierarchy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Running_Simh_Software
{
    public partial class Form1 : Form
    {
        // Replace with a concrete logger instance
        private static readonly ILog Simhlogger = LogManager.GetLogger(typeof(Form1));
        public Form1()
        {
            InitializeComponent();
        }

        static void ExecuteCommand(string command)
        {
            // Use the static logger
            Simhlogger.Info(command);

            try
            {
                string filename = @"/k  " + command;
                Simhlogger.Info(command);
                Process.Start("cmd", filename);
            }
            catch (Exception ex)
            {
                // Log error
                Simhlogger.Fatal("Failed - " + command.Trim());
                Simhlogger.Fatal(ex.Message);
                Simhlogger.Fatal(ex.Source);
            }
        }

        private void pDP10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Communication Manager - tp4311+Introduction_1900_Driver
            Simhlogger.Info("Starting PDP10 run");

            string arg = " C:\\simh\\Bin\\pdp10\\pdp10_Run.bat";

            if (File.Exists(arg))
            {
                ExecuteCommand(arg);
            }
            else
            {
                Simhlogger.Warn("File C:\\simh\\Bin\\pdp10\\pdp10_Run.bat does not exists");
            }

        }
    }
}
