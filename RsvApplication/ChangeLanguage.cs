using System;
using System.Configuration;
using System.Threading;
using System.Xml;

namespace RsvApplication
{
    // Handles the language setting stored in the application's config file.
    // The chosen language is saved there, then the app restarts and
    // Program.Main reads it back.
    public class ChangeLanguage
    {
        // Culture codes, in the SAME ORDER as the items in the language combo box:
        // 0 = English, 1 = French (Canada), 2 = Spanish
        public static readonly string[] Codes = { "en", "fr-CA", "es" };

        // Which combo-box item matches the language the app is running in right now
        public static int CurrentIndex()
        {
            string current = Thread.CurrentThread.CurrentUICulture.Name; // example: "fr-CA"
            int index = Array.IndexOf(Codes, current);
            return index < 0 ? 0 : index; // unknown language = English
        }

        // Changes the value of one <add key="..." value="..."/> line in the config file
        public void UpdateConfig(string key, string value)
        {
            // Open the config file (RsvApplication.exe.config) as an XML document
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);

            // Walk through the sections until we find <appSettings>
            foreach (XmlNode section in xmlDoc.DocumentElement.ChildNodes)
            {
                if (section.Name == "appSettings")
                {
                    // Look at every <add .../> line inside <appSettings>
                    foreach (XmlNode setting in section.ChildNodes)
                    {
                        // If its key matches, replace its value
                        if (setting.Attributes != null &&
                            setting.Attributes["key"] != null &&
                            setting.Attributes["key"].Value == key)
                        {
                            setting.Attributes["value"].Value = value;
                        }
                    }
                }
            }

            // Write the change back to the file, then make .NET re-read the section
            xmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}