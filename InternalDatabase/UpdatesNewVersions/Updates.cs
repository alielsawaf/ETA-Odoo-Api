using InternalDatabase.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace UpdatesNewVersions
{
    public class Updates
    {
        static string Folder = "Updates";
        public static string TargetDatabaseVersion = "3.6.9";
        public static void CheckNewUpdate()
        {

            UpdateFromFile();


            string CurrentDatabaseVersion = Info.Setting.DatabaseVersion;

            if (int.Parse(CurrentDatabaseVersion.Replace(".", "")) < 355)
            {

                string Path = "InternalDatabase.UpdatesNewVersions.ConvertOnDelete.sql";
                UpdateFromEmbeddedFile(Path);
            }
            if (int.Parse(TargetDatabaseVersion.Replace(".", "")) > int.Parse(CurrentDatabaseVersion.Replace(".", "")) && int.Parse(CurrentDatabaseVersion.Replace(".", "")) < 365)
            {

                string Path = "InternalDatabase.UpdatesNewVersions.UpdateFile.sql";
                UpdateFromEmbeddedFile(Path);
            }

            UpdateCurrentVersion();



        }

        private static void UpdateFromEmbeddedFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            var assembly = Assembly.GetExecutingAssembly();

            string script = "";
            using (Stream stream = assembly.GetManifestResourceStream(path))
            using (StreamReader reader = new StreamReader(stream))
            {
                script += reader.ReadToEnd();

            }
            ExcuteUpdate(script);

        }

        private static void UpdateFromFile()
        {
            CheckFolderUpdates();

            DirectoryInfo di = new DirectoryInfo(Folder);
            foreach (FileInfo fi in di.GetFiles("*.sql"))
            {
                FileInfo fileInfo = new FileInfo(fi.FullName);


                string script = System.IO.File.ReadAllText(fi.FullName, Encoding.UTF8);

                ExcuteUpdate(script);
                var db = new ApplicationDBContext();
                System.GC.Collect();
                System.GC.WaitForPendingFinalizers();
                fileInfo.IsReadOnly = false;
                fileInfo.Delete();

            }
        }

        private static void ExcuteUpdate(string script)
        {
            IEnumerable<string> commandStrings = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            var db = new ApplicationDBContext();
            using (var context = db)
            {
                using (var cmd = context.Database.GetDbConnection().CreateCommand())
                {

                    context.Database.OpenConnection();

                    foreach (string commandString in commandStrings)
                    {
                        if (!string.IsNullOrWhiteSpace(commandString.Trim()))
                        {

                            try
                            {
                                cmd.CommandText = commandString;
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception)
                            {
                                continue;
                            }

                        }
                    }

                }

            }
            db.Dispose();
        }


        public static async void UpdateCurrentVersion()
        {
            Info.Setting.DatabaseVersion = TargetDatabaseVersion;

            var db = new ApplicationDBContext();
            db.Settings.Update(Info.Setting);
            await db.SaveChangesAsync();
        }

        private static void CheckFolderUpdates()
        {
            if (!Directory.Exists(Folder))
            {
                try
                {
                    Directory.CreateDirectory(Folder);
                }
                catch (Exception)
                {

                }
            }
        }
    }
}
