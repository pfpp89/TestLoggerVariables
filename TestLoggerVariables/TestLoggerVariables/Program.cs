using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLoggerVariables
{
    internal class Program
    {

        // create a static logger field
        private static Logger logger = LogManager.GetCurrentClassLogger();

        static void Main(string[] args)
        {


            GlobalDiagnosticsContext.Set("OA_WORKING_CONTEXT", "ALL_PEK-");
            GlobalDiagnosticsContext.Set("OA_USER", "SYSTEM");
            GlobalDiagnosticsContext.Set("OA_PROJECT", "KIN");
            GlobalDiagnosticsContext.Set("OA_MODULE", "Administration");

            // Log some messages:
            logger.Trace("This is a Trace message");
            logger.Debug("This is a Debug message");
            logger.Info("This is a Info message");
            logger.Warn("This is a Warn message");
            logger.Error("This is an Error message");
            logger.Fatal("This is a fatal message");




        }
    }
}
