using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MedicalReportSystem
{
    public static class XmlStorage
    {

        public static bool Authenticate(string username, string password, out string role)
        {
            role = string.Empty;
            try
            {
                var doc = XDocument.Load(storuser.UsersFile);
                var user = doc.Root.Elements("User")
                    .FirstOrDefault(u => (string)u.Element("Username") == username && (string)u.Element("Password") == password);
                if (user != null)
                {
                    role = (string)user.Element("Role") ?? "doctor";
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                return false;
            }
        }

        public static void SaveReport(string fileName, XElement report)
        {
            try
            {
                var path = Path.Combine(storuser.ReportsFolder, fileName);
                report.Save(path);
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
        }
    

}
}
