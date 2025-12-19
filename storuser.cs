using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MedicalReportSystem
{
    public static class storuser
    {
        public static string DataFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        public static string UsersFile => Path.Combine(DataFolder, "users.xml");
        public static string ReportsFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");

        public static void Initialize()
        {
            try
            {
                Directory.CreateDirectory(DataFolder);
                Directory.CreateDirectory(ReportsFolder);
                if (!File.Exists(UsersFile))
                {
                    var doc = new XDocument(
                        new XElement("Users",
                            new XElement("User",
                                new XElement("Username", "admin"),
                                new XElement("Password", "123456"),
                                new XElement("Role", "admin")
                            ),
                            new XElement("User",
                                new XElement("Username", "doctor"),
                                new XElement("Password", "1234567"),
                                new XElement("Role", "doctor")
                            )
                        )
                    );
                    doc.Save(UsersFile);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
        }
    
}
}
