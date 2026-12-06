using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RsvApplication
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Read the saved Language from config file
            string language = ConfigurationManager.AppSettings["language"];
            //this basically makes it so if theres and error or by default its always english
            if (string.IsNullOrEmpty(language))
            {
                language = "en";
            }

            //CurrentCulture = number / date format
            //CurrentUICulture = which resource file the form and the strings use
            //they both must be set before the form is created so the form loads in correct format
            Thread.CurrentThread.CurrentCulture = new CultureInfo(language);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(language);


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ReservationApp());
        }
    }
}
